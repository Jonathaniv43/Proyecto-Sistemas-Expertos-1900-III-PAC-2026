using Microsoft.EntityFrameworkCore;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;
using Norvia.Tests.Infraestructura;
using Npgsql;

namespace Norvia.Tests.Archivos;

/// <summary>
/// HU-098 aplicada a la capa de archivos (D14, D15): el filtro global oculta archivos ajenos y las FK
/// compuestas impiden enlazar archivos de una empresa a recursos de otra aunque se salte la aplicación.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class AislamientoArchivosTests(NorviaApiFactory api)
{
    private readonly Escenario _escenario = new(api);

    private static Archivo ArchivoFalso(Guid empresaId, Guid tipoArchivoId, Guid? subidoPorId) =>
        new()
        {
            EmpresaId = empresaId,
            TipoArchivoId = tipoArchivoId,
            ClaveObjeto = $"empresas/{empresaId}/tarea/{Guid.NewGuid()}/{Guid.NewGuid()}",
            NombreOriginal = "prueba.pdf",
            TipoContenido = "application/pdf",
            TamanoBytes = 1024,
            HashSha256 = new string('a', 64),
            SubidoPorId = subidoPorId,
            Activo = true,
        };

    private static async Task<Guid> ObtenerTipoArchivoIdAsync(NorviaApiFactory api, string codigo)
    {
        await using var db = api.NuevoContexto(null);
        return await db.TipoArchivo.Where(t => t.Codigo == codigo).Select(t => t.Id).SingleAsync();
    }

    [Fact]
    public async Task El_filtro_global_oculta_archivos_de_otra_empresa()
    {
        var a = await _escenario.CrearEmpresaAsync("A-Arch");
        var b = await _escenario.CrearEmpresaAsync("B-Arch");

        var tipoId = await ObtenerTipoArchivoIdAsync(api, TipoArchivoCatalogo.CodigoEvidenciaTarea);

        await using (var db = api.NuevoContexto(null))
        {
            db.ChangeTracker.AutoDetectChangesEnabled = false;
            db.Archivo.Add(ArchivoFalso(a.EmpresaId, tipoId, a.AdminVinculoId));
            db.Archivo.Add(ArchivoFalso(b.EmpresaId, tipoId, b.AdminVinculoId));
            await db.SaveChangesAsync();
        }

        await using var dbA = api.NuevoContexto(a.EmpresaId);
        var archivosA = await dbA.Archivo.ToListAsync();
        Assert.All(archivosA, arch => Assert.Equal(a.EmpresaId, arch.EmpresaId));
        Assert.DoesNotContain(archivosA, arch => arch.EmpresaId == b.EmpresaId);
    }

    [Fact]
    public async Task Sin_sesion_de_empresa_la_tabla_archivo_no_devuelve_filas()
    {
        var a = await _escenario.CrearEmpresaAsync("A-Arch-Sin");
        var tipoId = await ObtenerTipoArchivoIdAsync(api, TipoArchivoCatalogo.CodigoFotografia);

        await using (var db = api.NuevoContexto(null))
        {
            db.ChangeTracker.AutoDetectChangesEnabled = false;
            db.Archivo.Add(ArchivoFalso(a.EmpresaId, tipoId, a.AdminVinculoId));
            await db.SaveChangesAsync();
        }

        await using var dbSin = api.NuevoContexto(null);
        Assert.Equal(0, await dbSin.Archivo.CountAsync());
    }

    [Fact]
    public async Task La_base_rechaza_enlazar_archivo_de_empresa_A_a_tarea_de_empresa_B()
    {
        var a = await _escenario.CrearEmpresaAsync("A-FK");
        var b = await _escenario.CrearEmpresaAsync("B-FK");

        var tipoId = await ObtenerTipoArchivoIdAsync(api, TipoArchivoCatalogo.CodigoEvidenciaTarea);

        // Archivo en empresa A.
        Guid archivoAId;
        await using (var dbSin = api.NuevoContexto(null))
        {
            dbSin.ChangeTracker.AutoDetectChangesEnabled = false;
            var archivo = ArchivoFalso(a.EmpresaId, tipoId, a.AdminVinculoId);
            dbSin.Archivo.Add(archivo);
            await dbSin.SaveChangesAsync();
            archivoAId = archivo.Id;
        }

        // Tarea en empresa B.
        Guid tareaBId;
        await using (var dbB = api.NuevoContexto(b.EmpresaId))
        {
            var tarea = new Norvia.Domain.Entities.Plan.Tarea
            {
                EmpresaId = b.EmpresaId,
                Titulo = "Tarea de prueba FK",
                CreadaPorId = b.AdminVinculoId,
                Prioridad = 1,
            };
            dbB.Tarea.Add(tarea);
            await dbB.SaveChangesAsync();
            tareaBId = tarea.Id;
        }

        // Intentar enlazar el archivo de A a la tarea de B con EmpresaId de A (FK compuesta violada).
        await using var dbMix = api.NuevoContexto(null);
        dbMix.ChangeTracker.AutoDetectChangesEnabled = false;
        dbMix.ArchivoTarea.Add(new ArchivoTarea
        {
            EmpresaId = a.EmpresaId,  // empresa A
            TareaId = tareaBId,        // tarea de B → viola FK compuesta (EmpresaId, TareaId)
            ArchivoId = archivoAId,
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => dbMix.SaveChangesAsync());
        Assert.IsType<PostgresException>(ex.InnerException);
    }

    [Fact]
    public async Task ArchivoVinculo_apunta_a_VinculoEmpresa_no_a_otra_empresa()
    {
        var a = await _escenario.CrearEmpresaAsync("A-Vinc");
        var b = await _escenario.CrearEmpresaAsync("B-Vinc");

        var tipoId = await ObtenerTipoArchivoIdAsync(api, TipoArchivoCatalogo.CodigoDocumentoIdentidad);

        Guid archivoAId;
        await using (var dbSin = api.NuevoContexto(null))
        {
            dbSin.ChangeTracker.AutoDetectChangesEnabled = false;
            var archivo = ArchivoFalso(a.EmpresaId, tipoId, a.AdminVinculoId);
            dbSin.Archivo.Add(archivo);
            await dbSin.SaveChangesAsync();
            archivoAId = archivo.Id;
        }

        // Intentar enlazar el archivo de A con el vínculo de B.
        await using var dbMix = api.NuevoContexto(null);
        dbMix.ChangeTracker.AutoDetectChangesEnabled = false;
        dbMix.ArchivoVinculo.Add(new ArchivoVinculo
        {
            EmpresaId = a.EmpresaId,
            VinculoEmpresaId = b.AdminVinculoId,  // vínculo de B → viola FK compuesta
            ArchivoId = archivoAId,
        });

        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => dbMix.SaveChangesAsync());
        Assert.IsType<PostgresException>(ex.InnerException);
    }
}
