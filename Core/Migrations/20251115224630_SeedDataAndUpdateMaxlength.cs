using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataAndUpdateMaxlength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Cleanings",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "CleaningType",
                table: "Cleanings",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.InsertData(
                table: "ConferenceHalls",
                columns: new[] { "Id", "Capacity", "Description", "Equipment", "HallName", "RentalCost", "Status" },
                values: new object[,]
                {
                    { 1, 50, "Сучасна конференц-зала для бізнес-заходів", "Проектор, екран, звукова система, мікрофони, Wi-Fi", "Київська зала", 5000m, "Вільний" },
                    { 2, 30, "Затишна зала для нарад та презентацій", "Телевізор, відеоконференц-зв'язок, флипчарт", "Львівська зала", 3000m, "Вільний" },
                    { 3, 100, "Велика зала для конференцій та семінарів", "2 проектори, сцена, професійна звукова система, освітлення", "Одеська зала", 10000m, "Зайнятий" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Email", "FirstName", "HireDate", "LastName", "PhoneNumber", "Position", "Status" },
                values: new object[,]
                {
                    { 1, "olena.kovalenko@hotel.com", "Олена", new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Коваленко", "+380501234567", "Менеджер", "Активний" },
                    { 2, "ivan.petrenko@hotel.com", "Іван", new DateTime(2021, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Петренко", "+380502345678", "Покоївка", "Активний" },
                    { 3, "maria.sydorenko@hotel.com", "Марія", new DateTime(2019, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Сидоренко", "+380503456789", "Технік", "Активний" },
                    { 4, "andriy.melnyk@hotel.com", "Андрій", new DateTime(2022, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Мельник", "+380504567890", "Покоївка", "Активний" },
                    { 5, "natalia.shevchenko@hotel.com", "Наталія", new DateTime(2020, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Шевченко", "+380505678901", "Адміністратор", "Активний" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Country", "Email", "FirstName", "LastName", "PassportDetails", "PhoneNumber", "Status" },
                values: new object[,]
                {
                    { 1, "United Kingdom", "john.smith@email.com", "John", "Smith", "AB1234567", "+441234567890", "VIP" },
                    { 2, "Україна", "anna.boyko@email.com", "Анна", "Бойко", "КА1234567", "+380671234567", "Звичайний" },
                    { 3, "USA", "michael.johnson@email.com", "Michael", "Johnson", "US9876543", "+12025551234", "Звичайний" },
                    { 4, "Україна", "oleksandr.tkachenko@email.com", "Олександр", "Ткаченко", "КВ2345678", "+380682345678", "VIP" },
                    { 5, "France", "sophie.martin@email.com", "Sophie", "Martin", "FR5678901", "+33612345678", "Звичайний" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Characteristics", "Description", "Floor", "MaxGuests", "PricePerDay", "RoomNumber", "Status", "Type" },
                values: new object[,]
                {
                    { 1, "Двоспальне ліжко, Wi-Fi, телевізор, кондиціонер", "Затишний номер з видом на місто", 1, 2, 1500m, "101", "Вільний", "Стандартний" },
                    { 2, "Дві односпальні ліжка, Wi-Fi, телевізор, міні-бар", "Комфортний номер для двох", 1, 2, 1600m, "102", "Зайнятий", "Стандартний" },
                    { 3, "Кінг-сайз ліжко, вітальня, міні-кухня, джакузі, балкон", "Просторий люкс з окремою вітальнею", 2, 4, 3500m, "201", "Вільний", "Люкс" },
                    { 4, "Двоспальне ліжко, диван-ліжко, дві ванні кімнати", "Ідеальний для сім'ї", 2, 4, 2500m, "202", "Вільний", "Сімейний" },
                    { 5, "2 спальні, вітальня, їдальня, кухня, 3 ванні, тераса", "Найкращий номер готелю", 3, 6, 8000m, "301", "Вільний", "Президентський" },
                    { 6, "Двоспальне ліжко, Wi-Fi, телевізор", "Економ варіант", 1, 2, 1400m, "103", "На ремонті", "Стандартний" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "ExecutionTime", "Name", "Price", "Status" },
                values: new object[,]
                {
                    { 1, "Доставка сніданку безпосередньо до номеру", "30-45 хвилин", "Сніданок у номер", 350m, "Доступна" },
                    { 2, "Професійне прання та прасування", "24 години", "Прання білизни", 250m, "Доступна" },
                    { 3, "Комфортабельний трансфер", "За розкладом", "Трансфер з/до аеропорту", 800m, "Доступна" },
                    { 4, "Розслаблюючий масаж від професіонала", "60 хвилин", "Масаж", 1200m, "Доступна" },
                    { 5, "Пізнавальна екскурсія з гідом", "3-4 години", "Екскурсія по місту", 1500m, "Доступна" }
                });

            migrationBuilder.InsertData(
                table: "Cleanings",
                columns: new[] { "Id", "CleaningType", "CompletedTime", "HousekeeperId", "RoomId", "ScheduledTime", "Status" },
                values: new object[,]
                {
                    { 1, "Повне прибирання", new DateTime(2024, 11, 15, 12, 30, 0, 0, DateTimeKind.Unspecified), 2, 1, new DateTime(2024, 11, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Завершене" },
                    { 2, "Щоденне прибирання", null, 2, 2, new DateTime(2024, 11, 16, 11, 0, 0, 0, DateTimeKind.Unspecified), "Заплановане" },
                    { 3, "Генеральне прибирання", null, 4, 3, new DateTime(2024, 11, 17, 9, 0, 0, 0, DateTimeKind.Unspecified), "В процесі" },
                    { 4, "Щоденне прибирання", new DateTime(2024, 11, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), 4, 4, new DateTime(2024, 11, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), "Завершене" }
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "ConferenceHallId", "EventEndTime", "EventStartTime", "GroupName", "NumberOfPeople", "OrganizerGuestId", "Status", "TechnicalRequirements" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2024, 12, 3, 18, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "IT Conference 2024", 80, 4, "Активний", "Високошвидкісний інтернет, проекційне обладнання" },
                    { 2, null, new DateTime(2024, 11, 22, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 20, 14, 0, 0, 0, DateTimeKind.Unspecified), "Весільна група Smith", 25, 1, "Активний", "Музичне обладнання, освітлення" }
                });

            migrationBuilder.InsertData(
                table: "KeyCards",
                columns: new[] { "Id", "ActivationDate", "CardCode", "ExpiryDate", "ReservationId", "RoomId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-102-2024-001", new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "Активний" },
                    { 2, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-201-2024-002", new DateTime(2024, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "Неактивний" },
                    { 3, new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-101-2024-003", new DateTime(2024, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, "Неактивний" },
                    { 4, new DateTime(2024, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "KC-202-2024-004", new DateTime(2024, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, "Активний" }
                });

            migrationBuilder.InsertData(
                table: "MaintenanceRequests",
                columns: new[] { "Id", "ClosedTime", "CreatedTime", "GuestId", "Priority", "ProblemDescription", "RoomId", "Status", "TechnicianId" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2024, 11, 14, 15, 30, 0, 0, DateTimeKind.Unspecified), 2, "Високий", "Не працює кондиціонер", 2, "В роботі", 3 },
                    { 2, null, new DateTime(2024, 11, 15, 9, 15, 0, 0, DateTimeKind.Unspecified), 5, "Середній", "Протікає кран у ванній", 4, "Відкрита", null },
                    { 3, new DateTime(2024, 11, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), null, "Низький", "Потрібна заміна лампочки", 1, "Закрита", 3 },
                    { 4, null, new DateTime(2024, 11, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), null, "Високий", "Капітальний ремонт ванної кімнати", 6, "В роботі", 3 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "BookingSource", "CheckInDate", "CheckOutDate", "GroupId", "GuestCount", "GuestId", "RoomId", "SpecialRequests", "Status", "TariffType" },
                values: new object[,]
                {
                    { 1, "Booking.com", new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 2, 2, "Потрібен дитячий ліжко", "Активне", "Не гнучкий" },
                    { 4, "Онлайн", new DateTime(2024, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4, 5, 4, "Необхідна дієтична їжа", "Активне", "Гнучкий" }
                });

            migrationBuilder.InsertData(
                table: "WorkShifts",
                columns: new[] { "Id", "EmployeeId", "EndTime", "Floor", "ShiftDate", "ShiftType", "StartTime", "Status" },
                values: new object[,]
                {
                    { 1, 2, new TimeSpan(0, 16, 0, 0, 0), 1, new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Завершена" },
                    { 2, 4, new TimeSpan(0, 0, 0, 0, 0), 2, new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0), "Завершена" },
                    { 3, 2, new TimeSpan(0, 16, 0, 0, 0), 1, new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Запланована" },
                    { 4, 4, new TimeSpan(0, 0, 0, 0, 0), 2, new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Денна", new TimeSpan(0, 16, 0, 0, 0), "Запланована" },
                    { 5, 5, new TimeSpan(0, 16, 0, 0, 0), null, new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Завершена" },
                    { 6, 5, new TimeSpan(0, 16, 0, 0, 0), null, new DateTime(2024, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ранкова", new TimeSpan(0, 8, 0, 0, 0), "Запланована" }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Currency", "GuestId", "OperationType", "PaymentMethod", "ReservationId", "TransactionStatus", "TransactionTime" },
                values: new object[,]
                {
                    { 1, 8000m, "UAH", null, "Оплата проживання", "Карта", 1, "Успішно", new DateTime(2024, 11, 10, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 2400m, "UAH", null, "Оплата послуг", "Карта", 4, "Успішно", new DateTime(2024, 11, 19, 12, 20, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ReservationServices",
                columns: new[] { "Id", "Quantity", "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[,]
                {
                    { 1, 2, 1, new DateTime(2024, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 1, 1, new DateTime(2024, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 4, 2, 4, new DateTime(2024, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, 1, 4, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "BookingSource", "CheckInDate", "CheckOutDate", "GroupId", "GuestCount", "GuestId", "RoomId", "SpecialRequests", "Status", "TariffType" },
                values: new object[,]
                {
                    { 2, "Онлайн", new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 1, 3, "Пізній check-in", "Підтверджене", "Гнучкий" },
                    { 3, "Телефон", new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 4, 1, "", "Підтверджене", "Не гнучкий" }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Currency", "GuestId", "OperationType", "PaymentMethod", "ReservationId", "TransactionStatus", "TransactionTime" },
                values: new object[,]
                {
                    { 2, 7000m, "UAH", null, "Оплата проживання", "Карта", 2, "Очікування", new DateTime(2024, 11, 15, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 1500m, "UAH", null, "Передоплата", "Готівка", 3, "Успішно", new DateTime(2024, 11, 25, 16, 45, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ReservationServices",
                columns: new[] { "Id", "Quantity", "ReservationId", "ServiceDate", "ServiceId" },
                values: new object[] { 3, 1, 2, new DateTime(2024, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Cleanings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "KeyCards",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MaintenanceRequests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ReservationServices",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "WorkShifts",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Cleanings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);

            migrationBuilder.AlterColumn<string>(
                name: "CleaningType",
                table: "Cleanings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40);
        }
    }
}
