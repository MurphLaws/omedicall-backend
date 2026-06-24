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

        // Roles
        var roles = new[] { "admin", "doctor", "patient" };
        var roleObjs = roles.Select(name => new Role { Id = Guid.NewGuid(), Name = name }).ToList();
        db.Roles.AddRange(roleObjs);
        await db.SaveChangesAsync();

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
            IsActive = true
        }).ToList();

        db.Users.AddRange(userObjs);
        await db.SaveChangesAsync();

        // Assign roles
        foreach (var user in users)
        {
            var userObj = userObjs.FirstOrDefault(u => u.Email == user.Email)!;
            var roleObj = roleObjs.FirstOrDefault(r => r.Name == user.Role)!;
            db.UserRoles.Add(new UserRole { UserId = userObj.Id, RoleId = roleObj.Id });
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

        // Articles
        db.Articles.AddRange(new[]
        {
            new Article { Id = Guid.NewGuid(), Title = "Cuidados esenciales para la salud cardíaca", Slug = "cuidados-salud-cardiaca", Summary = "Guía completa.", Body = "Lorem ipsum.", FeaturedImageUrl = "https://images.unsplash.com/photo-1631217868264-e5b90bb7e133?auto=format&fit=crop&w=600&q=70", Category = "Cardiología", AuthorName = "Dra. Morales", PublishedAt = DateTime.UtcNow },
            new Article { Id = Guid.NewGuid(), Title = "Nutrición infantil", Slug = "nutricion-infantil", Summary = "Para el desarrollo.", Body = "Lorem ipsum.", FeaturedImageUrl = "https://images.unsplash.com/photo-1631217868264-e5b90bb7e133?auto=format&fit=crop&w=600&q=70", Category = "Pediatría", AuthorName = "Dr. Castro", PublishedAt = DateTime.UtcNow },
            new Article { Id = Guid.NewGuid(), Title = "Salud mental en tiempos de estrés", Slug = "salud-mental", Summary = "Bienestar emocional.", Body = "Lorem ipsum.", FeaturedImageUrl = "https://images.unsplash.com/photo-1631217868264-e5b90bb7e133?auto=format&fit=crop&w=600&q=70", Category = "Psiquiatría", AuthorName = "Dr. Herrera", PublishedAt = DateTime.UtcNow },
        });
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

    private static Guid DeterministicGuid(string key)
    {
        using var md5 = System.Security.Cryptography.MD5.Create();
        var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(key));
        return new Guid(hash);
    }
}
