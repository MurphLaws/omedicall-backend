using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Domain;

namespace Omedicall.Api.Infrastructure;

public static class OmedicallSeeder
{
    public static async Task SeedAsync(OmedicallDbContext db, IServiceProvider sp)
    {
        // Don't seed if users already exist
        if (await db.Users.AnyAsync())
            return;

        // Roles (idempotent — don't duplicate on re-run)
        var roles = new[] { "admin", "doctor", "patient" };
        var existingRoles = await db.Roles.ToListAsync();
        var roleObjs = roles
            .Where(name => !existingRoles.Any(r => r.Name == name))
            .Select(name => new Role { Id = Guid.NewGuid(), Name = name })
            .ToList();
        if (roleObjs.Count > 0)
        {
            db.Roles.AddRange(roleObjs);
            await db.SaveChangesAsync();
        }
        // Get all roles (newly created + existing)
        var allRoles = await db.Roles.ToListAsync();

        // Users
        var users = new[]
        {
            new { Email = "admin@omedicall.test", FullName = "Admin OMEDICALL", Role = "admin" },
            new { Email = "juan.perez@omedicall.test", FullName = "Juan Pérez", Role = "patient" },
            new { Email = "maria.gomez@omedicall.test", FullName = "María Gómez", Role = "patient" },
            new { Email = "carlos.ramirez@omedicall.test", FullName = "Carlos Ramírez", Role = "patient" },
            new { Email = "ana.torres@omedicall.test", FullName = "Ana Torres", Role = "patient" },
            new { Email = "lucia.fernandez@omedicall.test", FullName = "Lucía Fernández", Role = "patient" },
            new { Email = "dra.morales@omedicall.test", FullName = "Dra. Patricia Morales", Role = "doctor" },
            new { Email = "dr.castro@omedicall.test", FullName = "Dr. Andrés Castro", Role = "doctor" },
            new { Email = "dra.rojas@omedicall.test", FullName = "Dra. Valentina Rojas", Role = "doctor" },
            new { Email = "dr.herrera@omedicall.test", FullName = "Dr. Felipe Herrera", Role = "doctor" },
            new { Email = "dra.nunez@omedicall.test", FullName = "Dra. Camila Núñez", Role = "doctor" },
        };

        var userObjs = users.Select(u => new User
        {
            Id = DeterministicGuid($"user:{u.Email}"),
            Email = u.Email,
            FullName = u.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo1234!"),
            IsActive = true,
            EmailVerified = true
        }).ToList();

        db.Users.AddRange(userObjs);
        await db.SaveChangesAsync();

        // Assign roles (idempotent — only add if not already assigned)
        foreach (var user in users)
        {
            var userObj = userObjs.FirstOrDefault(u => u.Email == user.Email)!;
            var roleObj = allRoles.FirstOrDefault(r => r.Name == user.Role)!;
            if (!await db.UserRoles.AnyAsync(ur => ur.UserId == userObj.Id && ur.RoleId == roleObj.Id))
            {
                db.UserRoles.Add(new UserRole { UserId = userObj.Id, RoleId = roleObj.Id });
            }
        }
        await db.SaveChangesAsync();

        // Specialties
        var specialties = new[] { "Cardiología", "Pediatría", "Psiquiatría", "Dermatología", "Medicina General", "Ginecología", "Neurología", "Ortopedia", "Nutrición", "Oftalmología" };
        var iconKeys = new[] { "heart", "baby", "brain", "skin", "stethoscope", "female", "nerve", "bone", "apple", "eye" };
        var specObjs = specialties.Select((s, i) => new Specialty
        {
            Id = DeterministicGuid($"specialty:{s}"),
            Name = s,
            Description = $"Especialidad médica en {s.ToLower()}.",
            IconKey = iconKeys[i]
        }).ToList();
        db.Specialties.AddRange(specObjs);
        await db.SaveChangesAsync();

        // Locations
        var locations = new[] {
            new { Name = "Sede Centro", Address = "Cra 10 #50-20", City = "Bogotá", IsVirtual = false, Phone = "601-555-0101" },
            new { Name = "Sede Norte", Address = "Cra 7 #120-30", City = "Bogotá", IsVirtual = false, Phone = "601-555-0102" },
            new { Name = "Sede Sur", Address = "Cra 5 #8-40", City = "Bogotá", IsVirtual = false, Phone = "601-555-0103" },
            new { Name = "Telemedicina", Address = (string?)null, City = (string?)null, IsVirtual = true, Phone = (string?)null },
        };
        var locObjs = locations.Select(l => new Location
        {
            Id = DeterministicGuid($"location:{l.Name}"),
            Name = l.Name,
            Address = l.Address ?? "",
            City = l.City ?? "",
            IsVirtual = l.IsVirtual,
            Phone = l.Phone ?? ""
        }).ToList();
        db.Locations.AddRange(locObjs);
        await db.SaveChangesAsync();

        // Doctors
        var doctorPhotos = new[]
        {
            "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?auto=format&fit=crop&w=400&q=70",
            "https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?auto=format&fit=crop&w=400&q=70",
            "https://images.unsplash.com/photo-1582750433449-648ed127bb54?auto=format&fit=crop&w=400&q=70",
            "https://images.unsplash.com/photo-1537368910025-700350fe46c7?auto=format&fit=crop&w=400&q=70",
            "https://images.unsplash.com/photo-1622253692010-333f2da6031d?auto=format&fit=crop&w=400&q=70"
        };
        var doctorSpecs = new[] { "Cardiología", "Medicina General", "Pediatría", "Psiquiatría", "Dermatología" };

        var doctors = userObjs.Where(u => u.Email.Contains("dra.") || u.Email.Contains("dr.")).ToList();
        for (int i = 0; i < doctors.Count; i++)
        {
            var doctor = doctors[i];
            var primarySpec = specObjs.First(s => s.Name == doctorSpecs[i]);
            var location = locObjs.First(l => l.Name == (i % 2 == 0 ? "Sede Centro" : "Sede Norte"));

            db.Doctors.Add(new DoctorProfile
            {
                Id = DeterministicGuid($"doctor:{doctor.Email}"),
                UserId = doctor.Id,
                FullName = doctor.FullName,
                PrimarySpecialtyId = primarySpec.Id,
                PrimarySpecialtyName = primarySpec.Name,
                LocationId = location.Id,
                LocationName = location.Name,
                Bio = $"Especialista en {primarySpec.Name}.",
                YearsExperience = 8 + i,
                ConsultationFee = 80 + (i * 10),
                PhotoUrl = doctorPhotos[i],
                RatingAverage = 4.5 + (i * 0.1),
                IsAcceptingPatients = true
            });
        }
        await db.SaveChangesAsync();

        // Patients
        var patients = userObjs.Where(u => u.Email.Contains("juan.") || u.Email.Contains("maria.") || u.Email.Contains("carlos.") || u.Email.Contains("ana.") || u.Email.Contains("lucia.")).ToList();
        foreach (var patient in patients)
        {
            db.Patients.Add(new PatientProfile
            {
                Id = DeterministicGuid($"patient:{patient.Email}"),
                UserId = patient.Id,
                FullName = patient.FullName,
                BirthDate = new DateOnly(1990, 1, 1),
                Gender = patient.FullName.Contains("ía") || patient.FullName.Contains("María") || patient.FullName.Contains("Ana") || patient.FullName.Contains("Lucía") ? "F" : "M",
                Phone = "601-555-0001",
                City = "Bogotá"
            });
        }
        await db.SaveChangesAsync();

        await db.SaveChangesAsync();

        // Notifications
        foreach (var patient in patients)
        {
            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = patient.Id,
                Title = "Tu cita está confirmada",
                Message = "Tu cita con el especialista ha sido confirmada.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        await db.SaveChangesAsync();
    }

    // Los artículos del blog se reconcilian en cada arranque (idempotente): así el
    // contenido editorial se puede actualizar con un redeploy aunque la DB ya tenga datos.
    public static async Task SeedArticlesAsync(OmedicallDbContext db)
    {
        var existing = await db.Articles.ToListAsync();
        if (existing.Count > 0)
            db.Articles.RemoveRange(existing);

        var now = DateTime.UtcNow;
        db.Articles.AddRange(new[]
        {
            new Article
            {
                Id = Guid.NewGuid(),
                Title = "5 señales de alerta para tu salud cardíaca que no debes ignorar",
                Slug = "senales-alerta-salud-cardiaca",
                Summary = "La enfermedad cardiovascular es la principal causa de muerte en Colombia. Reconocer a tiempo síntomas como la fatiga inusual, la presión en el pecho o la falta de aire puede salvar vidas.",
                Body = "Las enfermedades del corazón rara vez aparecen de un día para otro. El cuerpo suele enviar avisos meses antes de un evento grave, pero muchos pacientes los confunden con cansancio o estrés.\n\nLa primera señal es la fatiga desproporcionada: sentirse agotado tras esfuerzos que antes eran sencillos, como subir un piso de escaleras. La segunda es la disnea, esa sensación de que el aire no alcanza, especialmente al estar acostado. La tercera es la opresión o el ardor en el pecho que se irradia hacia el brazo izquierdo, la mandíbula o la espalda.\n\nA estas se suman las palpitaciones frecuentes y la hinchazón persistente en tobillos y piernas, que indica que el corazón no está bombeando con eficiencia. Ante cualquiera de estos signos, agendar una valoración cardiológica temprana marca la diferencia. Controlar la presión arterial, mantener un peso saludable y caminar 30 minutos al día siguen siendo las medidas con mayor evidencia para proteger el corazón.",
                FeaturedImageUrl = "https://images.unsplash.com/photo-1576091160550-2173dba999ef?auto=format&fit=crop&w=800&q=70",
                Category = "Cardiología",
                AuthorName = "Dra. Valentina Morales, cardióloga",
                PublishedAt = now.AddDays(-4)
            },
            new Article
            {
                Id = Guid.NewGuid(),
                Title = "Nutrición infantil: cómo armar el plato ideal según la edad",
                Slug = "nutricion-infantil-plato-ideal",
                Summary = "Entre los 2 y los 12 años se forman los hábitos alimentarios que acompañarán a tu hijo toda la vida. Una guía práctica para equilibrar energía, proteína y micronutrientes sin pelear en cada comida.",
                Body = "La alimentación en la infancia no se trata de cantidad, sino de proporción y variedad. La regla del plato saludable es un buen punto de partida: la mitad del plato con frutas y verduras, un cuarto con proteína (huevo, pollo, pescado, leguminosas) y el cuarto restante con cereales integrales o tubérculos.\n\nEntre los 2 y 5 años, los niños regulan su apetito de forma natural y pueden comer poco un día y más al siguiente; forzarlos suele ser contraproducente. Lo importante es ofrecer opciones nutritivas y dejar que ellos decidan la cantidad. A partir de los 6 años, con el inicio escolar, aumenta el gasto energético y conviene reforzar el desayuno con proteína y fibra para sostener la concentración.\n\nReducir las bebidas azucaradas y los ultraprocesados es la intervención de mayor impacto. El agua debe ser la bebida principal, y las frutas enteras deben preferirse sobre los jugos. Comer en familia, sin pantallas, es uno de los predictores más fuertes de una alimentación saludable a largo plazo.",
                FeaturedImageUrl = "https://images.unsplash.com/photo-1490645935967-10de6ba17061?auto=format&fit=crop&w=800&q=70",
                Category = "Pediatría",
                AuthorName = "Dr. Andrés Castro, pediatra",
                PublishedAt = now.AddDays(-11)
            },
            new Article
            {
                Id = Guid.NewGuid(),
                Title = "Salud mental en tiempos de estrés: herramientas que sí funcionan",
                Slug = "salud-mental-tiempos-estres",
                Summary = "El estrés sostenido afecta el sueño, la concentración y hasta el sistema inmune. Estas son las estrategias respaldadas por evidencia para recuperar el equilibrio y cuándo buscar ayuda profesional.",
                Body = "El estrés es una respuesta normal y adaptativa, pero cuando se prolonga deja de ser útil y empieza a desgastar. Los primeros sistemas en resentirse son el sueño y la digestión, seguidos por la concentración y el estado de ánimo.\n\nTres herramientas tienen el mayor respaldo científico. La primera es la regulación del sueño: acostarse y levantarse a horas fijas y evitar pantallas la hora previa. La segunda es la actividad física regular, que actúa como un antidepresivo natural al modular el cortisol y liberar endorfinas. La tercera es la práctica de respiración consciente o mindfulness, que con apenas diez minutos diarios reduce la activación del sistema nervioso.\n\nHablar con alguien de confianza alivia, pero no reemplaza la ayuda profesional. Si el malestar dura más de dos semanas, interfiere con el trabajo o las relaciones, o aparecen pensamientos de hacerse daño, es momento de consultar a un especialista. Pedir ayuda no es un signo de debilidad, sino de cuidado propio.",
                FeaturedImageUrl = "https://images.unsplash.com/photo-1499209974431-9dddcece7f88?auto=format&fit=crop&w=800&q=70",
                Category = "Psiquiatría",
                AuthorName = "Dr. Felipe Herrera, psiquiatra",
                PublishedAt = now.AddDays(-19)
            },
        });
        await db.SaveChangesAsync();
    }

    private static Guid DeterministicGuid(string key)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(key));
        return new Guid(hash);
    }
}
