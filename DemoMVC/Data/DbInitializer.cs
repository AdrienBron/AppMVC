using DemoMVC.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Departments.AnyAsync() ||
                await context.Doctors.AnyAsync() ||
                await context.Patients.AnyAsync() ||
                await context.Consultations.AnyAsync())
            {
                return;
            }

            var random = new Random(42);

            // =========================
            // 1. DEPARTEMENTS
            // =========================
            var departments = new List<Department>
            {
                new Department
                {
                    Name = "Cardiologie",
                    Location = "Bâtiment A - 2e étage",
                    ContactAddress = new Address
                    {
                        Street = "10 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Neurologie",
                    Location = "Bâtiment B - 1er étage",
                    ContactAddress = new Address
                    {
                        Street = "12 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Pédiatrie",
                    Location = "Bâtiment C - Rez-de-chaussée",
                    ContactAddress = new Address
                    {
                        Street = "14 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Radiologie",
                    Location = "Bâtiment D - 1er étage",
                    ContactAddress = new Address
                    {
                        Street = "16 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Urgences",
                    Location = "Bâtiment E - Rez-de-chaussée",
                    ContactAddress = new Address
                    {
                        Street = "18 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            var cardiology = departments.First(d => d.Name == "Cardiologie");
            var neurology = departments.First(d => d.Name == "Neurologie");
            var pediatrics = departments.First(d => d.Name == "Pédiatrie");
            var radiology = departments.First(d => d.Name == "Radiologie");
            var emergencies = departments.First(d => d.Name == "Urgences");

            var subDepartments = new List<Department>
            {
                new Department
                {
                    Name = "Cardiologie adulte",
                    Location = "Bâtiment A - 2e étage",
                    ParentDepartmentId = cardiology.Id,
                    ContactAddress = new Address
                    {
                        Street = "10 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Cardiologie pédiatrique",
                    Location = "Bâtiment A - 3e étage",
                    ParentDepartmentId = cardiology.Id,
                    ContactAddress = new Address
                    {
                        Street = "10 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Neurologie adulte",
                    Location = "Bâtiment B - 1er étage",
                    ParentDepartmentId = neurology.Id,
                    ContactAddress = new Address
                    {
                        Street = "12 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                },
                new Department
                {
                    Name = "Pédiatrie générale",
                    Location = "Bâtiment C - Rez-de-chaussée",
                    ParentDepartmentId = pediatrics.Id,
                    ContactAddress = new Address
                    {
                        Street = "14 rue de la Santé",
                        City = "Paris",
                        PostalCode = "75013",
                        Country = "France"
                    }
                }
            };

            context.Departments.AddRange(subDepartments);
            await context.SaveChangesAsync();

            var allDepartments = await context.Departments.ToListAsync();

            // =========================
            // 2. MEDECINS
            // =========================
            var doctors = new List<Doctor>
            {
                new Doctor { FirstName = "Jean", LastName = "Dupont", HireDate = new DateTime(2020, 1, 15), Salary = 5000m, Specialty = "Cardiologue", LicenseNumber = "LIC-0001", DepartmentId = cardiology.Id },
                new Doctor { FirstName = "Sophie", LastName = "Martin", HireDate = new DateTime(2021, 3, 10), Salary = 4800m, Specialty = "Cardiologue adulte", LicenseNumber = "LIC-0002", DepartmentId = subDepartments.First(d => d.Name == "Cardiologie adulte").Id },
                new Doctor { FirstName = "Claire", LastName = "Bernard", HireDate = new DateTime(2022, 6, 5), Salary = 4700m, Specialty = "Cardiologue pédiatrique", LicenseNumber = "LIC-0003", DepartmentId = subDepartments.First(d => d.Name == "Cardiologie pédiatrique").Id },
                new Doctor { FirstName = "Luc", LastName = "Moreau", HireDate = new DateTime(2019, 11, 20), Salary = 5100m, Specialty = "Cardiologue", LicenseNumber = "LIC-0004", DepartmentId = cardiology.Id },

                new Doctor { FirstName = "Nadia", LastName = "Roux", HireDate = new DateTime(2020, 5, 12), Salary = 4900m, Specialty = "Neurologue", LicenseNumber = "LIC-0005", DepartmentId = neurology.Id },
                new Doctor { FirstName = "Paul", LastName = "Garcia", HireDate = new DateTime(2021, 9, 18), Salary = 4600m, Specialty = "Neurologue adulte", LicenseNumber = "LIC-0006", DepartmentId = subDepartments.First(d => d.Name == "Neurologie adulte").Id },

                new Doctor { FirstName = "Julie", LastName = "Petit", HireDate = new DateTime(2018, 4, 8), Salary = 4500m, Specialty = "Pédiatre", LicenseNumber = "LIC-0007", DepartmentId = pediatrics.Id },
                new Doctor { FirstName = "Thomas", LastName = "Leroy", HireDate = new DateTime(2022, 2, 14), Salary = 4300m, Specialty = "Pédiatre généraliste", LicenseNumber = "LIC-0008", DepartmentId = subDepartments.First(d => d.Name == "Pédiatrie générale").Id },

                new Doctor { FirstName = "Emma", LastName = "Fontaine", HireDate = new DateTime(2019, 7, 1), Salary = 4400m, Specialty = "Radiologue", LicenseNumber = "LIC-0009", DepartmentId = radiology.Id },
                new Doctor { FirstName = "Hugo", LastName = "Mercier", HireDate = new DateTime(2023, 1, 9), Salary = 4200m, Specialty = "Radiologue", LicenseNumber = "LIC-0010", DepartmentId = radiology.Id },

                new Doctor { FirstName = "Camille", LastName = "Lambert", HireDate = new DateTime(2017, 10, 3), Salary = 5300m, Specialty = "Urgentiste", LicenseNumber = "LIC-0011", DepartmentId = emergencies.Id },
                new Doctor { FirstName = "Antoine", LastName = "Chevalier", HireDate = new DateTime(2021, 12, 20), Salary = 4700m, Specialty = "Urgentiste", LicenseNumber = "LIC-0012", DepartmentId = emergencies.Id }
            };

            context.Doctors.AddRange(doctors);
            await context.SaveChangesAsync();

            // Responsables
            cardiology.HeadDoctorId = doctors.First(d => d.DepartmentId == cardiology.Id).Id;
            neurology.HeadDoctorId = doctors.First(d => d.DepartmentId == neurology.Id).Id;
            pediatrics.HeadDoctorId = doctors.First(d => d.DepartmentId == pediatrics.Id).Id;
            radiology.HeadDoctorId = doctors.First(d => d.DepartmentId == radiology.Id).Id;
            emergencies.HeadDoctorId = doctors.First(d => d.DepartmentId == emergencies.Id).Id;

            foreach (var subDepartment in subDepartments)
            {
                subDepartment.HeadDoctorId = doctors.First(d => d.DepartmentId == subDepartment.Id).Id;
            }

            await context.SaveChangesAsync();

            // =========================
            // 3. INFIRMIERS
            // =========================
            var nurseFirstNames = new[] { "Julie", "Nina", "Laura", "Eva", "Sarah", "Manon", "Lina", "Chloé" };
            var nurseLastNames = new[] { "Lambert", "Robin", "Masson", "Nguyen", "Perrin", "Barbier", "Garnier", "Fabre" };
            var nurseServices = new[] { "Soins intensifs", "Hospitalisation", "Bloc opératoire", "Consultation", "Urgences" };
            var nurseGrades = new[] { "Junior", "Senior", "Référent" };

            var nurses = new List<Nurse>();

            for (int i = 0; i < 12; i++)
            {
                nurses.Add(new Nurse
                {
                    FirstName = nurseFirstNames[i % nurseFirstNames.Length],
                    LastName = nurseLastNames[i % nurseLastNames.Length] + i,
                    HireDate = new DateTime(2020 + (i % 4), 1 + (i % 12), 1 + (i % 20)),
                    Salary = 2200m + (i * 70),
                    DepartmentId = allDepartments[random.Next(allDepartments.Count)].Id,
                    Service = nurseServices[i % nurseServices.Length],
                    Grade = nurseGrades[i % nurseGrades.Length]
                });
            }

            context.Nurses.AddRange(nurses);

            // =========================
            // 4. PERSONNEL ADMINISTRATIF
            // =========================
            var adminFunctions = new[]
            {
                "Secrétaire médical",
                "Agent d'accueil",
                "Gestionnaire dossier patient",
                "Assistant administratif"
            };

            var admins = new List<AdministrativeStaff>();

            for (int i = 0; i < 8; i++)
            {
                admins.Add(new AdministrativeStaff
                {
                    FirstName = $"AdminPrenom{i + 1}",
                    LastName = $"AdminNom{i + 1}",
                    HireDate = new DateTime(2019 + (i % 5), 2 + (i % 10), 5 + (i % 20)),
                    Salary = 2000m + (i * 90),
                    DepartmentId = allDepartments[random.Next(allDepartments.Count)].Id,
                    Function = adminFunctions[i % adminFunctions.Length]
                });
            }

            context.AdministrativeStaffs.AddRange(admins);
            await context.SaveChangesAsync();

            // =========================
            // 5. PATIENTS
            // =========================
            var patientFirstNames = new[]
            {
                "Alice", "Thomas", "Emma", "Lucas", "Léa", "Hugo", "Jade", "Noah", "Anna", "Louis",
                "Mila", "Gabriel", "Inès", "Arthur", "Rose", "Maël", "Zoé", "Raphaël", "Nina", "Paul"
            };

            var patientLastNames = new[]
            {
                "Durand", "Petit", "Robert", "Richard", "Morel", "Simon", "Laurent", "Lefebvre", "Michel", "Garcia",
                "David", "Bertrand", "Roux", "Vincent", "Fournier", "Moreau", "Girard", "Andre", "Mercier", "Dupuis"
            };

            var cities = new[] { "Paris", "Lyon", "Marseille", "Lille", "Bordeaux", "Nantes", "Toulouse", "Nice" };

            var patients = new List<Patient>();

            for (int i = 1; i <= 40; i++)
            {
                var city = cities[random.Next(cities.Length)];

                patients.Add(new Patient
                {
                    MedicalRecordNumber = $"MRN-{i:0000}",
                    FirstName = patientFirstNames[(i - 1) % patientFirstNames.Length],
                    LastName = patientLastNames[(i - 1) % patientLastNames.Length] + i,
                    DateOfBirth = new DateTime(1955 + random.Next(55), random.Next(1, 13), random.Next(1, 28)),
                    Address = new Address
                    {
                        Street = $"{10 + i} rue Exemple",
                        City = city,
                        PostalCode = $"{random.Next(10000, 95999)}",
                        Country = "France"
                    },
                    PhoneNumber = $"06{random.Next(10000000, 99999999)}",
                    Email = $"patient{i}@example.com"
                });
            }

            context.Patients.AddRange(patients);
            await context.SaveChangesAsync();

            // =========================
            // 6. CONSULTATIONS
            // =========================
            var consultationNotes = new[]
            {
                "Consultation de suivi",
                "Première visite",
                "Contrôle annuel",
                "Examen complémentaire",
                "Bilan médical",
                "Suivi post-traitement"
            };

            var consultationStatuses = new[] { "Planned", "Completed", "Cancelled" };

            var consultations = new List<Consultation>();
            var existingKeys = new HashSet<string>();

            for (int i = 0; i < 120; i++)
            {
                var patient = patients[random.Next(patients.Count)];
                var doctor = doctors[random.Next(doctors.Count)];

                var date = DateTime.Now.Date
                    .AddDays(random.Next(-30, 60))
                    .AddHours(8 + random.Next(0, 9))
                    .AddMinutes(random.Next(0, 2) * 30);

                var key = $"{patient.Id}-{doctor.Id}-{date:yyyyMMddHHmm}";

                if (existingKeys.Contains(key))
                {
                    i--;
                    continue;
                }

                existingKeys.Add(key);

                string status;
                if (date < DateTime.Now)
                    status = random.Next(0, 10) < 8 ? "Completed" : "Cancelled";
                else
                    status = random.Next(0, 10) < 8 ? "Planned" : "Cancelled";

                consultations.Add(new Consultation
                {
                    PatientId = patient.Id,
                    DoctorId = doctor.Id,
                    ConsultationDate = date,
                    Status = status,
                    Notes = consultationNotes[random.Next(consultationNotes.Length)]
                });
            }

            context.Consultations.AddRange(consultations);
            await context.SaveChangesAsync();
        }
    }
}