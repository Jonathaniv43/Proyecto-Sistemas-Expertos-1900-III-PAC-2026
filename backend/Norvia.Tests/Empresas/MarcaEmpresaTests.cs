using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Application.Common.Auditoria;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Empresas;

/// <summary>
/// HU-121 (D31, RN-97, RN-98): color y logo de la empresa. Solo el admin los cambia, los cuatro roles los leen, cada
/// tipo de logo tiene uno activo, nada se borra y una empresa nunca ve la marca de otra.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class MarcaEmpresaTests(NorviaApiFactory api)
{
    private readonly Escenario _escenario = new(api);

    // PNG mínimo: firma de 8 bytes + relleno (el validador revisa la firma real, RN-88).
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 13, 0x49, 0x48, 0x44, 0x52];

    private static MultipartFormDataContent FormLogo(string tipo, byte[]? bytes = null, string mime = "image/png", string nombre = "logo.png")
    {
        var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(bytes ?? Png) { Headers = { ContentType = new(mime) } }, "archivo", nombre);
        form.Add(new StringContent(tipo), "tipo");
        return form;
    }

    [Fact]
    public async Task Sin_personalizar_la_marca_es_el_tema_de_Norvia()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Vacia");

        var json = await Escenario.Json(await empresa.Cliente.GetAsync("/api/empresas/marca"));

        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("colorMarca").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("logoClaro").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("logoOscuro").ValueKind);
    }

    [Fact]
    public async Task Admin_guarda_el_color_en_mayusculas_y_queda_en_la_auditoria()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Color");

        var r = await empresa.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#0f766e" });

        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("#0F766E", (await Escenario.Json(r)).GetProperty("colorMarca").GetString());
        var get = await Escenario.Json(await empresa.Cliente.GetAsync("/api/empresas/marca"));
        Assert.Equal("#0F766E", get.GetProperty("colorMarca").GetString());

        await using var db = api.NuevoContexto(empresa.EmpresaId);
        Assert.Equal(1, await db.RegistroAuditoria.CountAsync(a => a.Accion == AccionesAuditoria.EmpresaColorActualizado));
    }

    [Theory]
    [InlineData("0F766E")]
    [InlineData("#0F766")]
    [InlineData("#GGGGGG")]
    [InlineData("")]
    public async Task Un_color_con_otro_formato_responde_400(string color)
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-ColorMal");

        var r = await empresa.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = color });

        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }

    [Fact]
    public async Task Un_color_poco_legible_se_guarda_igual()
    {
        // RN-98: el contraste no se valida en el servidor; la web ajusta o advierte.
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Amarillo");

        var r = await empresa.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#FACC15" });

        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
    }

    [Fact]
    public async Task Subir_un_logo_nuevo_reemplaza_al_anterior_y_lo_deja_en_el_historial()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Logo");

        var r1 = await empresa.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro, nombre: "uno.png"));
        Assert.Equal(HttpStatusCode.OK, r1.StatusCode);
        var primero = (await Escenario.Json(r1)).GetProperty("logoClaro");
        Assert.Equal("uno.png", primero.GetProperty("nombreOriginal").GetString());
        Assert.False(string.IsNullOrWhiteSpace(primero.GetProperty("url").GetString()));

        var r2 = await empresa.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro, nombre: "dos.png"));
        var json = await Escenario.Json(r2);
        Assert.Equal("dos.png", json.GetProperty("logoClaro").GetProperty("nombreOriginal").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("logoOscuro").ValueKind);

        await using var db = api.NuevoContexto(empresa.EmpresaId);
        var logos = await db.ArchivoEmpresa.Select(ae => ae.Archivo).ToListAsync();
        Assert.Equal(2, logos.Count);                 // nada se borra
        Assert.Single(logos, a => a.Activo);          // un solo activo por tipo (RN-90)
        Assert.All(logos, a => Assert.StartsWith($"empresas/{empresa.EmpresaId}/empresa/{empresa.EmpresaId}/", a.ClaveObjeto));
    }

    [Fact]
    public async Task Claro_y_oscuro_conviven_y_se_puede_quitar_uno()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Quitar");
        await empresa.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro));
        var r = await empresa.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoOscuro));
        var ambos = await Escenario.Json(r);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, ambos.GetProperty("logoClaro").ValueKind);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, ambos.GetProperty("logoOscuro").ValueKind);

        var q = await empresa.Cliente.PatchAsJsonAsync("/api/empresas/marca/logos/logo_oscuro/estado", new { activo = false });

        Assert.Equal(HttpStatusCode.OK, q.StatusCode);
        var json = await Escenario.Json(q);
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, json.GetProperty("logoClaro").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, json.GetProperty("logoOscuro").ValueKind);
    }

    [Fact]
    public async Task Quitar_con_activo_true_o_un_tipo_desconocido_responde_400()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-QuitarMal");

        var activoTrue = await empresa.Cliente.PatchAsJsonAsync("/api/empresas/marca/logos/logo_claro/estado", new { activo = true });
        var tipoMal = await empresa.Cliente.PatchAsJsonAsync("/api/empresas/marca/logos/fotografia/estado", new { activo = false });

        Assert.Equal(HttpStatusCode.BadRequest, activoTrue.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tipoMal.StatusCode);
    }

    [Fact]
    public async Task Un_logo_svg_pesado_o_de_otro_tipo_se_rechaza()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-LogoMal");
        var svg = "<svg xmlns='http://www.w3.org/2000/svg'/>"u8.ToArray();
        var grande = new byte[(1024 * 1024) + 1];
        Png.CopyTo(grande, 0);

        var rSvg = await empresa.Cliente.PostAsync("/api/empresas/marca/logos",
            FormLogo(TipoArchivoCatalogo.CodigoLogoClaro, svg, "image/svg+xml", "logo.svg"));
        var rGrande = await empresa.Cliente.PostAsync("/api/empresas/marca/logos",
            FormLogo(TipoArchivoCatalogo.CodigoLogoClaro, grande));
        var rFirma = await empresa.Cliente.PostAsync("/api/empresas/marca/logos",
            FormLogo(TipoArchivoCatalogo.CodigoLogoClaro, "no soy un png"u8.ToArray()));
        var rTipo = await empresa.Cliente.PostAsync("/api/empresas/marca/logos",
            FormLogo(TipoArchivoCatalogo.CodigoFotografia));

        Assert.Equal(HttpStatusCode.BadRequest, rSvg.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, rGrande.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, rFirma.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, rTipo.StatusCode);
        await using var db = api.NuevoContexto(empresa.EmpresaId);
        Assert.False(await db.ArchivoEmpresa.AnyAsync());
    }

    [Fact]
    public async Task Volver_al_tema_de_Norvia_quita_color_y_logos_sin_borrarlos()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Marca-Restablecer");
        await empresa.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#1E3A5F" });
        await empresa.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro));

        var r = await empresa.Cliente.PostAsync("/api/empresas/marca/restablecimiento", null);

        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        var get = await Escenario.Json(await empresa.Cliente.GetAsync("/api/empresas/marca"));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, get.GetProperty("colorMarca").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, get.GetProperty("logoClaro").ValueKind);

        await using var db = api.NuevoContexto(empresa.EmpresaId);
        Assert.Equal(1, await db.ArchivoEmpresa.CountAsync());
        Assert.False(await db.ArchivoEmpresa.AnyAsync(ae => ae.Archivo.Activo));
        Assert.Equal(1, await db.RegistroAuditoria.CountAsync(a => a.Accion == AccionesAuditoria.EmpresaMarcaRestablecida));
    }

    [Theory]
    [InlineData("responsable_sst")]
    [InlineData("colaborador")]
    [InlineData("encuestado")]
    public async Task Los_demas_roles_ven_la_marca_pero_no_la_cambian(string rol)
    {
        var empresa = await _escenario.CrearEmpresaAsync($"Marca-{rol}");
        await empresa.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#0F766E" });
        var cliente = await _escenario.ClienteConRolAsync(empresa, rol);

        var get = await cliente.GetAsync("/api/empresas/marca");
        var color = await cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#DC2626" });
        var logo = await cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro));
        var quitar = await cliente.PatchAsJsonAsync("/api/empresas/marca/logos/logo_claro/estado", new { activo = false });
        var restablecer = await cliente.PostAsync("/api/empresas/marca/restablecimiento", null);

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.Equal("#0F766E", (await Escenario.Json(get)).GetProperty("colorMarca").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, color.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, logo.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, quitar.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, restablecer.StatusCode);
    }

    [Fact]
    public async Task El_staff_de_plataforma_no_lee_ni_cambia_la_marca()
    {
        var staff = await _escenario.ClienteStaffAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync("/api/empresas/marca")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await staff.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#0F766E" })).StatusCode);
    }

    [Fact]
    public async Task Una_empresa_nunca_ve_la_marca_de_otra()
    {
        // HU-098: el filtro global y las FK compuestas mantienen cada logo en su empresa.
        var a = await _escenario.CrearEmpresaAsync("Marca-AislA");
        var b = await _escenario.CrearEmpresaAsync("Marca-AislB");
        await a.Cliente.PutAsJsonAsync("/api/empresas/marca/color", new { colorMarca = "#0F766E" });
        await a.Cliente.PostAsync("/api/empresas/marca/logos", FormLogo(TipoArchivoCatalogo.CodigoLogoClaro));

        var deB = await Escenario.Json(await b.Cliente.GetAsync("/api/empresas/marca"));
        var restablecerB = await b.Cliente.PostAsync("/api/empresas/marca/restablecimiento", null);

        Assert.Equal(System.Text.Json.JsonValueKind.Null, deB.GetProperty("colorMarca").ValueKind);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, deB.GetProperty("logoClaro").ValueKind);
        Assert.Equal(HttpStatusCode.OK, restablecerB.StatusCode);
        var deA = await Escenario.Json(await a.Cliente.GetAsync("/api/empresas/marca"));
        Assert.Equal("#0F766E", deA.GetProperty("colorMarca").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, deA.GetProperty("logoClaro").ValueKind);
    }
}
