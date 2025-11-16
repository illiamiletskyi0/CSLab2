using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Extension
{
    public static class ModelBuilderExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            SeedEmployees(modelBuilder);
            SeedGuests(modelBuilder);
            SeedRooms(modelBuilder);
            SeedConferenceHalls(modelBuilder);
            SeedServices(modelBuilder);
            SeedGroups(modelBuilder);
            SeedReservations(modelBuilder);
            SeedKeyCards(modelBuilder);
            SeedPayments(modelBuilder);
            SeedReservationServices(modelBuilder);
            SeedCleanings(modelBuilder);
            SeedMaintenanceRequests(modelBuilder);
            SeedWorkShifts(modelBuilder);
        }

        private static void SeedEmployees(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().HasData(
                new Employee
                {
                    Id = 1,
                    FirstName = "Олена",
                    LastName = "Коваленко",
                    PhoneNumber = "+380501234567",
                    Email = "olena.kovalenko@hotel.com",
                    Position = "Менеджер",
                    Status = "Активний",
                    HireDate = new DateTime(2020, 1, 15)
                },
                new Employee
                {
                    Id = 2,
                    FirstName = "Іван",
                    LastName = "Петренко",
                    PhoneNumber = "+380502345678",
                    Email = "ivan.petrenko@hotel.com",
                    Position = "Покоївка",
                    Status = "Активний",
                    HireDate = new DateTime(2021, 3, 20)
                },
                new Employee
                {
                    Id = 3,
                    FirstName = "Марія",
                    LastName = "Сидоренко",
                    PhoneNumber = "+380503456789",
                    Email = "maria.sydorenko@hotel.com",
                    Position = "Технік",
                    Status = "Активний",
                    HireDate = new DateTime(2019, 6, 10)
                },
                new Employee
                {
                    Id = 4,
                    FirstName = "Андрій",
                    LastName = "Мельник",
                    PhoneNumber = "+380504567890",
                    Email = "andriy.melnyk@hotel.com",
                    Position = "Покоївка",
                    Status = "Активний",
                    HireDate = new DateTime(2022, 2, 1)
                },
                new Employee
                {
                    Id = 5,
                    FirstName = "Наталія",
                    LastName = "Шевченко",
                    PhoneNumber = "+380505678901",
                    Email = "natalia.shevchenko@hotel.com",
                    Position = "Адміністратор",
                    Status = "Активний",
                    HireDate = new DateTime(2020, 9, 15)
                }
            );
        }

        private static void SeedGuests(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>().HasData(
                new Guest
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Smith",
                    PhoneNumber = "+441234567890",
                    Email = "john.smith@email.com",
                    PassportDetails = "AB1234567",
                    Country = "United Kingdom",
                    Status = "VIP"
                },
                new Guest
                {
                    Id = 2,
                    FirstName = "Анна",
                    LastName = "Бойко",
                    PhoneNumber = "+380671234567",
                    Email = "anna.boyko@email.com",
                    PassportDetails = "КА1234567",
                    Country = "Україна",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 3,
                    FirstName = "Michael",
                    LastName = "Johnson",
                    PhoneNumber = "+12025551234",
                    Email = "michael.johnson@email.com",
                    PassportDetails = "US9876543",
                    Country = "USA",
                    Status = "Звичайний"
                },
                new Guest
                {
                    Id = 4,
                    FirstName = "Олександр",
                    LastName = "Ткаченко",
                    PhoneNumber = "+380682345678",
                    Email = "oleksandr.tkachenko@email.com",
                    PassportDetails = "КВ2345678",
                    Country = "Україна",
                    Status = "VIP"
                },
                new Guest
                {
                    Id = 5,
                    FirstName = "Sophie",
                    LastName = "Martin",
                    PhoneNumber = "+33612345678",
                    Email = "sophie.martin@email.com",
                    PassportDetails = "FR5678901",
                    Country = "France",
                    Status = "Звичайний"
                }
            );
        }

        private static void SeedRooms(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = 1,
                    RoomNumber = "101",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Затишний номер з видом на місто",
                    MaxGuests = 2,
                    Characteristics = "Двоспальне ліжко, Wi-Fi, телевізор, кондиціонер",
                    Status = "Вільний",
                    PricePerDay = 1500m
                },
                new Room
                {
                    Id = 2,
                    RoomNumber = "102",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Комфортний номер для двох",
                    MaxGuests = 2,
                    Characteristics = "Дві односпальні ліжка, Wi-Fi, телевізор, міні-бар",
                    Status = "Зайнятий",
                    PricePerDay = 1600m
                },
                new Room
                {
                    Id = 3,
                    RoomNumber = "201",
                    Floor = 2,
                    Type = "Люкс",
                    Description = "Просторий люкс з окремою вітальнею",
                    MaxGuests = 4,
                    Characteristics = "Кінг-сайз ліжко, вітальня, міні-кухня, джакузі, балкон",
                    Status = "Вільний",
                    PricePerDay = 3500m
                },
                new Room
                {
                    Id = 4,
                    RoomNumber = "202",
                    Floor = 2,
                    Type = "Сімейний",
                    Description = "Ідеальний для сім'ї",
                    MaxGuests = 4,
                    Characteristics = "Двоспальне ліжко, диван-ліжко, дві ванні кімнати",
                    Status = "Вільний",
                    PricePerDay = 2500m
                },
                new Room
                {
                    Id = 5,
                    RoomNumber = "301",
                    Floor = 3,
                    Type = "Президентський",
                    Description = "Найкращий номер готелю",
                    MaxGuests = 6,
                    Characteristics = "2 спальні, вітальня, їдальня, кухня, 3 ванні, тераса",
                    Status = "Вільний",
                    PricePerDay = 8000m
                },
                new Room
                {
                    Id = 6,
                    RoomNumber = "103",
                    Floor = 1,
                    Type = "Стандартний",
                    Description = "Економ варіант",
                    MaxGuests = 2,
                    Characteristics = "Двоспальне ліжко, Wi-Fi, телевізор",
                    Status = "На ремонті",
                    PricePerDay = 1400m
                }
            );
        }

        private static void SeedConferenceHalls(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ConferenceHall>().HasData(
                new ConferenceHall
                {
                    Id = 1,
                    HallName = "Київська зала",
                    Capacity = 50,
                    Description = "Сучасна конференц-зала для бізнес-заходів",
                    Equipment = "Проектор, екран, звукова система, мікрофони, Wi-Fi",
                    RentalCost = 5000m,
                    Status = "Вільний"
                },
                new ConferenceHall
                {
                    Id = 2,
                    HallName = "Львівська зала",
                    Capacity = 30,
                    Description = "Затишна зала для нарад та презентацій",
                    Equipment = "Телевізор, відеоконференц-зв'язок, флипчарт",
                    RentalCost = 3000m,
                    Status = "Вільний"
                },
                new ConferenceHall
                {
                    Id = 3,
                    HallName = "Одеська зала",
                    Capacity = 100,
                    Description = "Велика зала для конференцій та семінарів",
                    Equipment = "2 проектори, сцена, професійна звукова система, освітлення",
                    RentalCost = 10000m,
                    Status = "Зайнятий"
                }
            );
        }

        private static void SeedServices(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "Сніданок у номер",
                    Description = "Доставка сніданку безпосередньо до номеру",
                    ExecutionTime = "30-45 хвилин",
                    Status = "Доступна",
                    Price = 350m
                },
                new Service
                {
                    Id = 2,
                    Name = "Прання білизни",
                    Description = "Професійне прання та прасування",
                    ExecutionTime = "24 години",
                    Status = "Доступна",
                    Price = 250m
                },
                new Service
                {
                    Id = 3,
                    Name = "Трансфер з/до аеропорту",
                    Description = "Комфортабельний трансфер",
                    ExecutionTime = "За розкладом",
                    Status = "Доступна",
                    Price = 800m
                },
                new Service
                {
                    Id = 4,
                    Name = "Масаж",
                    Description = "Розслаблюючий масаж від професіонала",
                    ExecutionTime = "60 хвилин",
                    Status = "Доступна",
                    Price = 1200m
                },
                new Service
                {
                    Id = 5,
                    Name = "Екскурсія по місту",
                    Description = "Пізнавальна екскурсія з гідом",
                    ExecutionTime = "3-4 години",
                    Status = "Доступна",
                    Price = 1500m
                }
            );
        }

        private static void SeedGroups(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Group>().HasData(
                new Group
                {
                    Id = 1,
                    GroupName = "IT Conference 2024",
                    NumberOfPeople = 80,
                    Status = "Активний",
                    TechnicalRequirements = "Високошвидкісний інтернет, проекційне обладнання",
                    EventStartTime = new DateTime(2024, 12, 1, 9, 0, 0),
                    EventEndTime = new DateTime(2024, 12, 3, 18, 0, 0),
                    ConferenceHallId = 3,
                    OrganizerGuestId = 4
                },
                new Group
                {
                    Id = 2,
                    GroupName = "Весільна група Smith",
                    NumberOfPeople = 25,
                    Status = "Активний",
                    TechnicalRequirements = "Музичне обладнання, освітлення",
                    EventStartTime = new DateTime(2024, 11, 20, 14, 0, 0),
                    EventEndTime = new DateTime(2024, 11, 22, 12, 0, 0),
                    ConferenceHallId = null,
                    OrganizerGuestId = 1
                }
            );
        }

        private static void SeedReservations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reservation>().HasData(
                new Reservation
                {
                    Id = 1,
                    CheckInDate = new DateTime(2024, 11, 10),
                    CheckOutDate = new DateTime(2024, 11, 15),
                    TariffType = "Не гнучкий",
                    Status = "Активне",
                    GuestCount = 2,
                    SpecialRequests = "Потрібен дитячий ліжко",
                    BookingSource = "Booking.com",
                    GuestId = 2,
                    RoomId = 2,
                    GroupId = null
                },
                new Reservation
                {
                    Id = 2,
                    CheckInDate = new DateTime(2024, 11, 20),
                    CheckOutDate = new DateTime(2024, 11, 22),
                    TariffType = "Гнучкий",
                    Status = "Підтверджене",
                    GuestCount = 2,
                    SpecialRequests = "Пізній check-in",
                    BookingSource = "Онлайн",
                    GuestId = 1,
                    RoomId = 3,
                    GroupId = 2
                },
                new Reservation
                {
                    Id = 3,
                    CheckInDate = new DateTime(2024, 12, 1),
                    CheckOutDate = new DateTime(2024, 12, 3),
                    TariffType = "Не гнучкий",
                    Status = "Підтверджене",
                    GuestCount = 1,
                    SpecialRequests = "",
                    BookingSource = "Телефон",
                    GuestId = 4,
                    RoomId = 1,
                    GroupId = 1
                },
                new Reservation
                {
                    Id = 4,
                    CheckInDate = new DateTime(2024, 11, 18),
                    CheckOutDate = new DateTime(2024, 11, 25),
                    TariffType = "Гнучкий",
                    Status = "Активне",
                    GuestCount = 4,
                    SpecialRequests = "Необхідна дієтична їжа",
                    BookingSource = "Онлайн",
                    GuestId = 5,
                    RoomId = 4,
                    GroupId = null
                }
            );
        }

        private static void SeedKeyCards(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KeyCard>().HasData(
                new KeyCard
                {
                    Id = 1,
                    CardCode = "KC-102-2024-001",
                    Status = "Активний",
                    RoomId = 2,
                    ActivationDate = new DateTime(2024, 11, 10),
                    ExpiryDate = new DateTime(2024, 11, 15)
                },
                new KeyCard
                {
                    Id = 2,
                    CardCode = "KC-201-2024-002",
                    Status = "Неактивний",
                    RoomId = 3,
                    ActivationDate = new DateTime(2024, 11, 20),
                    ExpiryDate = new DateTime(2024, 11, 22)
                },
                new KeyCard
                {
                    Id = 3,
                    CardCode = "KC-101-2024-003",
                    Status = "Неактивний",
                    RoomId = 1,
                    ActivationDate = new DateTime(2024, 12, 1),
                    ExpiryDate = new DateTime(2024, 12, 3)
                },
                new KeyCard
                {
                    Id = 4,
                    CardCode = "KC-202-2024-004",
                    Status = "Активний",
                    RoomId = 4,
                    ActivationDate = new DateTime(2024, 11, 18),
                    ExpiryDate = new DateTime(2024, 11, 25)
                }
            );
        }

        private static void SeedPayments(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>().HasData(
                new Payment
                {
                    Id = 1,
                    OperationType = "Оплата проживання",
                    Amount = 8000m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 10, 14, 30, 0),
                    ReservationId = 1
                },
                new Payment
                {
                    Id = 2,
                    OperationType = "Оплата проживання",
                    Amount = 7000m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Очікування",
                    TransactionTime = new DateTime(2024, 11, 15, 10, 0, 0),
                    ReservationId = 2
                },
                new Payment
                {
                    Id = 3,
                    OperationType = "Передоплата",
                    Amount = 1500m,
                    PaymentMethod = "Готівка",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 25, 16, 45, 0),
                    ReservationId = 3
                },
                new Payment
                {
                    Id = 4,
                    OperationType = "Оплата послуг",
                    Amount = 2400m,
                    PaymentMethod = "Карта",
                    Currency = "UAH",
                    TransactionStatus = "Успішно",
                    TransactionTime = new DateTime(2024, 11, 19, 12, 20, 0),
                    ReservationId = 4
                }
            );
        }

        private static void SeedReservationServices(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReservationService>().HasData(
                new ReservationService
                {
                    Id = 1,
                    ReservationId = 1,
                    ServiceId = 1,
                    ServiceDate = new DateTime(2024, 11, 11),
                    Quantity = 2
                },
                new ReservationService
                {
                    Id = 2,
                    ReservationId = 1,
                    ServiceId = 2,
                    ServiceDate = new DateTime(2024, 11, 12),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 3,
                    ReservationId = 2,
                    ServiceId = 3,
                    ServiceDate = new DateTime(2024, 11, 20),
                    Quantity = 1
                },
                new ReservationService
                {
                    Id = 4,
                    ReservationId = 4,
                    ServiceId = 4,
                    ServiceDate = new DateTime(2024, 11, 19),
                    Quantity = 2
                },
                new ReservationService
                {
                    Id = 5,
                    ReservationId = 4,
                    ServiceId = 5,
                    ServiceDate = new DateTime(2024, 11, 20),
                    Quantity = 1
                }
            );
        }

        private static void SeedCleanings(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cleaning>().HasData(
                new Cleaning
                {
                    Id = 1,
                    CleaningType = "Повне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 15, 10, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 15, 12, 30, 0),
                    Status = "Завершене",
                    HousekeeperId = 2,
                    RoomId = 1
                },
                new Cleaning
                {
                    Id = 2,
                    CleaningType = "Щоденне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 16, 11, 0, 0),
                    CompletedTime = null,
                    Status = "Заплановане",
                    HousekeeperId = 2,
                    RoomId = 2
                },
                new Cleaning
                {
                    Id = 3,
                    CleaningType = "Генеральне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 17, 9, 0, 0),
                    CompletedTime = null,
                    Status = "В процесі",
                    HousekeeperId = 4,
                    RoomId = 3
                },
                new Cleaning
                {
                    Id = 4,
                    CleaningType = "Щоденне прибирання",
                    ScheduledTime = new DateTime(2024, 11, 16, 14, 0, 0),
                    CompletedTime = new DateTime(2024, 11, 16, 15, 0, 0),
                    Status = "Завершене",
                    HousekeeperId = 4,
                    RoomId = 4
                }
            );
        }

        private static void SeedMaintenanceRequests(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MaintenanceRequest>().HasData(
                new MaintenanceRequest
                {
                    Id = 1,
                    ProblemDescription = "Не працює кондиціонер",
                    Priority = "Високий",
                    Status = "В роботі",
                    CreatedTime = new DateTime(2024, 11, 14, 15, 30, 0),
                    ClosedTime = null,
                    RoomId = 2,
                    TechnicianId = 3,
                    GuestId = 2
                },
                new MaintenanceRequest
                {
                    Id = 2,
                    ProblemDescription = "Протікає кран у ванній",
                    Priority = "Середній",
                    Status = "Відкрита",
                    CreatedTime = new DateTime(2024, 11, 15, 9, 15, 0),
                    ClosedTime = null,
                    RoomId = 4,
                    TechnicianId = null,
                    GuestId = 5
                },
                new MaintenanceRequest
                {
                    Id = 3,
                    ProblemDescription = "Потрібна заміна лампочки",
                    Priority = "Низький",
                    Status = "Закрита",
                    CreatedTime = new DateTime(2024, 11, 10, 18, 0, 0),
                    ClosedTime = new DateTime(2024, 11, 11, 10, 0, 0),
                    RoomId = 1,
                    TechnicianId = 3,
                    GuestId = null
                },
                new MaintenanceRequest
                {
                    Id = 4,
                    ProblemDescription = "Капітальний ремонт ванної кімнати",
                    Priority = "Високий",
                    Status = "В роботі",
                    CreatedTime = new DateTime(2024, 11, 5, 10, 0, 0),
                    ClosedTime = null,
                    RoomId = 6,
                    TechnicianId = 3,
                    GuestId = null
                }
            );
        }

        private static void SeedWorkShifts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkShift>().HasData(
                new WorkShift
                {
                    Id = 1,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 2,
                    Floor = 1
                },
                new WorkShift
                {
                    Id = 2,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 3,
                    ShiftDate = new DateTime(2024, 11, 16),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 2,
                    Floor = 1
                },
                new WorkShift
                {
                    Id = 4,
                    ShiftDate = new DateTime(2024, 11, 16),
                    ShiftType = "Денна",
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 4,
                    Floor = 2
                },
                new WorkShift
                {
                    Id = 5,
                    ShiftDate = new DateTime(2024, 11, 15),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Завершена",
                    EmployeeId = 5,
                    Floor = null
                },
                new WorkShift
                {
                    Id = 6,
                    ShiftDate = new DateTime(2024, 11, 16),
                    ShiftType = "Ранкова",
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(16, 0, 0),
                    Status = "Запланована",
                    EmployeeId = 5,
                    Floor = null
                }
            );
        }
    }
}