using ConstruBudget.DataAccess.Context;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConstruBudget.DataAccess.Seeders;

/// <summary>
/// Pobla los datos maestros (capítulos, materiales, actividades, rendimientos)
/// y unos datos de ejemplo. Es IDEMPOTENTE: cada bloque verifica si ya hay datos
/// antes de insertar, así reiniciar la API no duplica nada.
///
/// NOTA: los rendimientos (ActivityMaterial.Quantity) son valores de referencia
/// CONSERVADORES y APROXIMADOS para vivienda; se pueden ajustar según la región
/// y el sistema constructivo.
/// </summary>
public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        SeedChapters(db);
        SeedMaterials(db);
        SeedActivitiesAndYields(db);
        SeedSampleData(db);
    }

    // ----------------------------------------------------------------- Capítulos
    private static void SeedChapters(AppDbContext db)
    {
        if (db.Chapters.Any()) return;

        var chapters = new[]
        {
            new Chapter { Name = "Cimentación", Order = 1 },
            new Chapter { Name = "Estructura", Order = 2 },
            new Chapter { Name = "Mampostería", Order = 3 },
            new Chapter { Name = "Cubierta", Order = 4 },
            new Chapter { Name = "Acabados", Order = 5 },
            new Chapter { Name = "Instalaciones hidráulicas", Order = 6 },
            new Chapter { Name = "Instalaciones eléctricas", Order = 7 },
        };

        db.Chapters.AddRange(chapters);
        db.SaveChanges();
    }

    // ---------------------------------------------------------------- Materiales
    private static void SeedMaterials(AppDbContext db)
    {
        if (db.Materials.Any()) return;

        var materials = new[]
        {
            new Material { Name = "Cemento gris", Unit = UnitType.Bulto, Category = MaterialCategory.Cemento, UnitPrice = 28000 },
            new Material { Name = "Arena", Unit = UnitType.M3, Category = MaterialCategory.Agregados, UnitPrice = 85000 },
            new Material { Name = "Grava", Unit = UnitType.M3, Category = MaterialCategory.Agregados, UnitPrice = 90000 },
            new Material { Name = "Hierro 1/2\"", Unit = UnitType.Kg, Category = MaterialCategory.Acero, UnitPrice = 4500 },
            new Material { Name = "Alambre negro", Unit = UnitType.Kg, Category = MaterialCategory.Acero, UnitPrice = 6000 },
            new Material { Name = "Formaleta", Unit = UnitType.M2, Category = MaterialCategory.Madera, UnitPrice = 12000 },
            new Material { Name = "Bloque #4", Unit = UnitType.Und, Category = MaterialCategory.Ceramica, UnitPrice = 1800 },
            new Material { Name = "Ladrillo", Unit = UnitType.Und, Category = MaterialCategory.Ceramica, UnitPrice = 900 },
            new Material { Name = "Malla electrosoldada", Unit = UnitType.M2, Category = MaterialCategory.Acero, UnitPrice = 15000 },
            new Material { Name = "Teja", Unit = UnitType.M2, Category = MaterialCategory.Otro, UnitPrice = 22000 },
            new Material { Name = "Perfil metálico", Unit = UnitType.ML, Category = MaterialCategory.Acero, UnitPrice = 18000 },
            new Material { Name = "Tornillo", Unit = UnitType.Und, Category = MaterialCategory.Otro, UnitPrice = 300 },
            new Material { Name = "Madera estructural", Unit = UnitType.ML, Category = MaterialCategory.Madera, UnitPrice = 9000 },
            new Material { Name = "Pintura anticorrosiva", Unit = UnitType.Bulto, Category = MaterialCategory.Pintura, UnitPrice = 45000 },
            new Material { Name = "Yeso", Unit = UnitType.Bulto, Category = MaterialCategory.Otro, UnitPrice = 16000 },
            new Material { Name = "Pintura vinilo", Unit = UnitType.Bulto, Category = MaterialCategory.Pintura, UnitPrice = 75000 },
            new Material { Name = "Cerámica piso", Unit = UnitType.M2, Category = MaterialCategory.Ceramica, UnitPrice = 35000 },
            new Material { Name = "Pegante cerámico", Unit = UnitType.Bulto, Category = MaterialCategory.Otro, UnitPrice = 20000 },
            new Material { Name = "Tubo PVC 1/2\"", Unit = UnitType.ML, Category = MaterialCategory.Tuberia, UnitPrice = 4000 },
            new Material { Name = "Tubo PVC 4\"", Unit = UnitType.ML, Category = MaterialCategory.Tuberia, UnitPrice = 12000 },
            new Material { Name = "Codo PVC", Unit = UnitType.Und, Category = MaterialCategory.Tuberia, UnitPrice = 1500 },
            new Material { Name = "Pegante PVC", Unit = UnitType.Und, Category = MaterialCategory.Tuberia, UnitPrice = 18000 },
            new Material { Name = "Cable #12", Unit = UnitType.ML, Category = MaterialCategory.Electrico, UnitPrice = 2500 },
            new Material { Name = "Tubería PVC eléctrica", Unit = UnitType.ML, Category = MaterialCategory.Electrico, UnitPrice = 3000 },
            new Material { Name = "Caja eléctrica", Unit = UnitType.Und, Category = MaterialCategory.Electrico, UnitPrice = 2000 },
            new Material { Name = "Breaker", Unit = UnitType.Und, Category = MaterialCategory.Electrico, UnitPrice = 12000 },
            new Material { Name = "Toma eléctrica", Unit = UnitType.Und, Category = MaterialCategory.Electrico, UnitPrice = 4500 },
        };

        db.Materials.AddRange(materials);
        db.SaveChanges();
    }

    // ----------------------------------------------- Actividades + rendimientos
    private static void SeedActivitiesAndYields(AppDbContext db)
    {
        if (db.Activities.Any()) return;

        var chapters = db.Chapters.ToDictionary(c => c.Name);
        var materials = db.Materials.ToDictionary(m => m.Name);

        // Helper: construye un ActivityMaterial validando que el material exista.
        ActivityMaterial Yield(string materialName, decimal quantity)
        {
            if (!materials.TryGetValue(materialName, out var material))
                throw new InvalidOperationException(
                    $"Seeder: el material '{materialName}' no existe. Revisá el nombre en el rendimiento.");
            return new ActivityMaterial { Material = material, Quantity = quantity };
        }

        // Helper: construye una Activity con sus rendimientos.
        Activity Act(string chapterName, string name, UnitType unit, params ActivityMaterial[] yields)
        {
            if (!chapters.TryGetValue(chapterName, out var chapter))
                throw new InvalidOperationException(
                    $"Seeder: el capítulo '{chapterName}' no existe.");
            var activity = new Activity { Name = name, Unit = unit, Chapter = chapter };
            foreach (var y in yields) activity.ActivityMaterials.Add(y);
            return activity;
        }

        var activities = new List<Activity>
        {
            // ----------------------------------------------------- Cimentación
            Act("Cimentación", "Zapatas", UnitType.Und,
                Yield("Cemento gris", 1.2m), Yield("Arena", 0.1m), Yield("Grava", 0.12m),
                Yield("Hierro 1/2\"", 8m), Yield("Alambre negro", 0.5m)),
            Act("Cimentación", "Viga de cimentación", UnitType.ML,
                Yield("Cemento gris", 0.4m), Yield("Arena", 0.04m), Yield("Grava", 0.05m),
                Yield("Hierro 1/2\"", 5m)),
            Act("Cimentación", "Placa de cimentación", UnitType.M2,
                Yield("Cemento gris", 0.3m), Yield("Arena", 0.03m), Yield("Grava", 0.04m),
                Yield("Malla electrosoldada", 1m)),

            // ------------------------------------------------------- Estructura
            Act("Estructura", "Columna", UnitType.ML,
                Yield("Cemento gris", 0.5m), Yield("Arena", 0.05m), Yield("Grava", 0.06m),
                Yield("Hierro 1/2\"", 10m), Yield("Formaleta", 1m)),
            Act("Estructura", "Viga", UnitType.ML,
                Yield("Cemento gris", 0.45m), Yield("Arena", 0.045m), Yield("Grava", 0.055m),
                Yield("Hierro 1/2\"", 8m), Yield("Formaleta", 1m)),
            Act("Estructura", "Placa entrepiso", UnitType.M2,
                Yield("Cemento gris", 0.35m), Yield("Arena", 0.035m), Yield("Grava", 0.045m),
                Yield("Malla electrosoldada", 1m)),
            Act("Estructura", "Escalera", UnitType.Und,
                Yield("Cemento gris", 6m), Yield("Arena", 0.6m), Yield("Grava", 0.7m),
                Yield("Hierro 1/2\"", 60m), Yield("Formaleta", 10m)),

            // ------------------------------------------------------ Mampostería
            Act("Mampostería", "Muro en bloque", UnitType.M2,
                Yield("Bloque #4", 13m), Yield("Cemento gris", 0.18m), Yield("Arena", 0.02m)),
            Act("Mampostería", "Muro en ladrillo", UnitType.M2,
                Yield("Ladrillo", 60m), Yield("Cemento gris", 0.2m), Yield("Arena", 0.025m)),

            // --------------------------------------------------------- Cubierta
            Act("Cubierta", "Estructura metálica", UnitType.M2,
                Yield("Perfil metálico", 1.2m), Yield("Tornillo", 8m), Yield("Pintura anticorrosiva", 0.05m)),
            Act("Cubierta", "Estructura en madera", UnitType.M2,
                Yield("Madera estructural", 1.5m), Yield("Tornillo", 6m)),
            Act("Cubierta", "Instalación de tejas", UnitType.M2,
                Yield("Teja", 1.1m), Yield("Tornillo", 4m)),

            // --------------------------------------------------------- Acabados
            Act("Acabados", "Pañete", UnitType.M2,
                Yield("Cemento gris", 0.12m), Yield("Arena", 0.02m)),
            Act("Acabados", "Estuco", UnitType.M2,
                Yield("Yeso", 0.15m)),
            Act("Acabados", "Pintura", UnitType.M2,
                Yield("Pintura vinilo", 0.05m)),
            Act("Acabados", "Piso cerámico", UnitType.M2,
                Yield("Cerámica piso", 1.05m), Yield("Pegante cerámico", 0.25m)),
            Act("Acabados", "Enchape", UnitType.M2,
                Yield("Cerámica piso", 1.05m), Yield("Pegante cerámico", 0.3m)),

            // --------------------------------------- Instalaciones hidráulicas
            Act("Instalaciones hidráulicas", "Red de agua", UnitType.ML,
                Yield("Tubo PVC 1/2\"", 1.05m), Yield("Codo PVC", 0.3m), Yield("Pegante PVC", 0.02m)),
            Act("Instalaciones hidráulicas", "Punto sanitario", UnitType.Und,
                Yield("Tubo PVC 4\"", 2m), Yield("Codo PVC", 2m), Yield("Pegante PVC", 0.1m)),

            // ---------------------------------------- Instalaciones eléctricas
            Act("Instalaciones eléctricas", "Salida/toma eléctrica", UnitType.Und,
                Yield("Cable #12", 8m), Yield("Tubería PVC eléctrica", 3m),
                Yield("Caja eléctrica", 1m), Yield("Toma eléctrica", 1m)),
            Act("Instalaciones eléctricas", "Canalización", UnitType.ML,
                Yield("Tubería PVC eléctrica", 1.05m), Yield("Cable #12", 2.2m)),
        };

        db.Activities.AddRange(activities);
        db.SaveChanges();
    }

    // ------------------------------------------------------- Datos de ejemplo
    private static void SeedSampleData(AppDbContext db)
    {
        if (db.Clients.Any()) return;

        var client = new Client
        {
            Name = "Familia García",
            Phone = "3001234567",
            Email = "familia.garcia@example.com"
        };
        db.Clients.Add(client);
        db.SaveChanges();

        var project = new Project
        {
            Name = "Casa Familia García",
            Address = "Calle 10 # 20-30, Medellín",
            Status = ProjectStatus.Active,
            ClientId = client.Id
        };
        db.Projects.Add(project);
        db.SaveChanges();

        // Busca actividades por nombre para armar las cantidades de obra de ejemplo.
        var byName = db.Activities.ToDictionary(a => a.Name);

        void AddActivity(string activityName, decimal quantity, string? notes = null)
        {
            if (!byName.TryGetValue(activityName, out var activity)) return;
            db.ProjectActivities.Add(new ProjectActivity
            {
                ProjectId = project.Id,
                ActivityId = activity.Id,
                Quantity = quantity,
                Notes = notes
            });
        }

        // Casa de un piso (~60 m²). Cantidades de referencia que recorren toda la
        // obra: de la cimentación a los acabados e instalaciones.

        // Cimentación
        AddActivity("Zapatas", 9m, "Una por columna");
        AddActivity("Viga de cimentación", 42m, "Perímetro + ejes internos");
        AddActivity("Placa de cimentación", 60m, "Área construida en planta");

        // Estructura
        AddActivity("Columna", 24m, "9 columnas, altura ~2.7 m");
        AddActivity("Viga", 38m, "Vigas de amarre perimetrales");

        // Mampostería
        AddActivity("Muro en bloque", 95m, "Fachadas y divisiones internas");
        AddActivity("Muro en ladrillo", 12m, "Fachada principal a la vista");

        // Cubierta
        AddActivity("Estructura en madera", 70m, "Cerchas y correas");
        AddActivity("Instalación de tejas", 70m);

        // Acabados
        AddActivity("Pañete", 180m, "Muros por ambas caras");
        AddActivity("Estuco", 150m, "Áreas interiores");
        AddActivity("Pintura", 150m);
        AddActivity("Piso cerámico", 50m, "Áreas sociales y alcobas");
        AddActivity("Enchape", 25m, "Baños y cocina");

        // Instalaciones hidráulicas
        AddActivity("Red de agua", 35m);
        AddActivity("Punto sanitario", 4m, "Baño, cocina y lavadero");

        // Instalaciones eléctricas
        AddActivity("Salida/toma eléctrica", 18m);
        AddActivity("Canalización", 60m);

        db.SaveChanges();
    }
}
