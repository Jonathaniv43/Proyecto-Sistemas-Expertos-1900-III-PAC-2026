using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Documentos;

/// <summary>
/// HU-076: las versiones vigentes juntas para imprimirlas, con la portada de la empresa. Sin borradores ni versiones
/// reemplazadas, sin documentos de otra empresa (HU-098) y solo para el admin y el Responsable SST.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class ImprimirVigentesTests(NorviaApiFactory api)
{
    private const string Ruta = "/api/documentos/vigentes/impresion";
    private readonly Escenario _escenario = new(api);

    [Fact]
    public async Task Entrega_solo_las_vigentes_de_la_empresa_politicas_primero_y_por_titulo()
    {
        var (empresa, responsable, plantilla) = await EmpresaConPlantillaAsync();
        var procedimiento = await GenerarAsync(responsable, plantilla, "A. Procedimiento de investigación");
        var politicaB = await GenerarAsync(responsable, plantilla, "B. Política de seguridad");
        var politicaA = await GenerarAsync(responsable, plantilla, "A. Política de salud");
        await GenerarAsync(responsable, plantilla, "C. Política en borrador");
        await using (var db = api.NuevoContexto(empresa.EmpresaId))
        {
            (await db.Documento.SingleAsync(d => d.Id == procedimiento)).TipoDocumento = TipoDocumento.Procedimiento;
            await db.SaveChangesAsync();
        }
        foreach (var id in new[] { procedimiento, politicaB, politicaA }) await AprobarAsync(responsable, id);

        // La política B pasa a la versión 2: la v1 queda reemplazada. La política A abre un borrador v2 sin aprobar.
        await NuevaVersionAsync(responsable, politicaB, "# Versión 2 aprobada");
        await AprobarAsync(responsable, politicaB);
        await NuevaVersionAsync(responsable, politicaA, "# Versión 2 en borrador");

        // Otra empresa con su propia política vigente.
        var (_, otraResponsable, otraPlantilla) = await EmpresaConPlantillaAsync();
        await AprobarAsync(otraResponsable, await GenerarAsync(otraResponsable, otraPlantilla, "Política ajena"));

        foreach (var cliente in new[] { empresa.Cliente, responsable })
        {
            var r = await cliente.GetAsync(Ruta);
            Assert.Equal(HttpStatusCode.OK, r.StatusCode);
            var json = await Escenario.Json(r);

            Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("empresa").GetProperty("razonSocial").GetString()));
            Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("empresa").GetProperty("rtn").GetString()));
            Assert.True(json.TryGetProperty("generadoEn", out _));

            var docs = json.GetProperty("documentos").EnumerateArray().ToList();
            Assert.Equal(new[] { politicaA, politicaB, procedimiento }, docs.Select(d => d.GetProperty("id").GetGuid()).ToArray());
            Assert.Equal(new[] { "politica", "politica", "procedimiento" },
                docs.Select(d => d.GetProperty("tipoDocumento").GetString()).ToArray());

            // La A sigue con su v1 vigente (el borrador v2 no sale); la B sale solo con su v2.
            Assert.Equal(1, docs[0].GetProperty("numeroVersion").GetInt32());
            Assert.DoesNotContain("borrador", docs[0].GetProperty("contenido").GetString());
            Assert.Equal(2, docs[1].GetProperty("numeroVersion").GetInt32());
            Assert.Equal("# Versión 2 aprobada", docs[1].GetProperty("contenido").GetString());
            Assert.All(docs, d =>
            {
                Assert.False(string.IsNullOrWhiteSpace(d.GetProperty("aprobadaPorNombre").GetString()));
                Assert.True(d.TryGetProperty("vigenteDesde", out _));
            });
        }
    }

    [Fact]
    public async Task Sin_vigentes_entrega_la_lista_vacia()
    {
        var (_, responsable, plantilla) = await EmpresaConPlantillaAsync();
        await GenerarAsync(responsable, plantilla, "Solo un borrador");

        var json = await Escenario.Json(await responsable.GetAsync(Ruta));

        Assert.Empty(json.GetProperty("documentos").EnumerateArray());
    }

    [Fact]
    public async Task La_portada_es_de_la_empresa_de_la_sesion()
    {
        var (empresa, responsable, plantilla) = await EmpresaConPlantillaAsync();
        await AprobarAsync(responsable, await GenerarAsync(responsable, plantilla, "Política propia"));
        var (otra, otraResponsable, _) = await EmpresaConPlantillaAsync();

        string propia, ajena;
        await using (var db = api.NuevoContexto(empresaId: null))
        {
            propia = (await db.Empresa.SingleAsync(e => e.Id == empresa.EmpresaId)).RazonSocial;
            ajena = (await db.Empresa.SingleAsync(e => e.Id == otra.EmpresaId)).RazonSocial;
        }

        var deLaOtra = await Escenario.Json(await otraResponsable.GetAsync(Ruta));
        Assert.Equal(ajena, deLaOtra.GetProperty("empresa").GetProperty("razonSocial").GetString());
        Assert.Empty(deLaOtra.GetProperty("documentos").EnumerateArray());

        var deLaPropia = await Escenario.Json(await responsable.GetAsync(Ruta));
        Assert.Equal(propia, deLaPropia.GetProperty("empresa").GetProperty("razonSocial").GetString());
        Assert.Single(deLaPropia.GetProperty("documentos").EnumerateArray());
    }

    [Theory]
    [InlineData("colaborador")]
    [InlineData("encuestado")]
    public async Task Otros_roles_no_pueden_imprimirlas(string rol)
    {
        var (empresa, _, _) = await EmpresaConPlantillaAsync();
        var cliente = await _escenario.ClienteConRolAsync(empresa, rol);

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync(Ruta)).StatusCode);
    }

    [Fact]
    public async Task El_staff_de_plataforma_no_puede_imprimirlas()
    {
        var staff = await _escenario.ClienteStaffAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync(Ruta)).StatusCode);
    }

    // ---------- Apoyo ----------

    private async Task<(EmpresaDePrueba Empresa, HttpClient Responsable, Guid Plantilla)> EmpresaConPlantillaAsync()
    {
        var empresa = await _escenario.CrearEmpresaAsync($"Imp{Guid.NewGuid():N}"[..12], rubroId: 1);
        var responsable = await _escenario.ClienteResponsableSstAsync(empresa, $"sst.{Guid.NewGuid():N}@pruebas.hn");
        var plantilla = new PlantillaDocumento
        {
            Codigo = $"i_{Guid.NewGuid():N}"[..20], Titulo = "Plantilla impresión", TipoDocumento = TipoDocumento.Politica,
            Contenido = "# Política de {{RazonSocial}}\n\nLa empresa cumple el reglamento."
        };
        await using (var db = api.NuevoContexto(empresaId: null))
        {
            db.PlantillaDocumento.Add(plantilla);
            await db.SaveChangesAsync();
        }
        return (empresa, responsable, plantilla.Id);
    }

    private static async Task<Guid> GenerarAsync(HttpClient cliente, Guid plantilla, string titulo)
    {
        var r = await cliente.PostAsJsonAsync("/api/documentos/generacion", new { plantillaDocumentoId = plantilla, titulo });
        r.EnsureSuccessStatusCode();
        return (await Escenario.Json(r)).GetProperty("id").GetGuid();
    }

    private static async Task AprobarAsync(HttpClient cliente, Guid id) =>
        (await cliente.PostAsync($"/api/documentos/{id}/aprobacion", null)).EnsureSuccessStatusCode();

    private static async Task NuevaVersionAsync(HttpClient cliente, Guid id, string contenido)
    {
        (await cliente.PostAsync($"/api/documentos/{id}/versiones", null)).EnsureSuccessStatusCode();
        (await cliente.PutAsJsonAsync($"/api/documentos/{id}/borrador", new { contenido })).EnsureSuccessStatusCode();
    }
}
