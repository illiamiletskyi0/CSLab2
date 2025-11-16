using Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

RoomQueryService roomQueryService = new RoomQueryService();
CleaningQueryService cleaningQueryService = new CleaningQueryService();
EmployeeQueryService employeeQueryService = new EmployeeQueryService();
GuestQueryService guestQueryService = new GuestQueryService();
PaymentQueryService paymentQueryService = new PaymentQueryService();
ReservationQueryService reservationQueryService = new ReservationQueryService();
ServiceQueryService serviceQueryService = new ServiceQueryService();



paymentQueryService.GetSuccessfulPayments();
roomQueryService.GetAvailableRooms();
roomQueryService.GetFirstLuxuryRoom();
roomQueryService.FindRoomById(1);
roomQueryService.GetRoomsSortedByPrice();
roomQueryService.GetRoomStatistics();
roomQueryService.GetAveragePriceStatistics();
roomQueryService.GetRoomsGroupedByFloor();

guestQueryService.GetVipGuests();
guestQueryService.GetGuestByEmail();
guestQueryService.GetGuestsByCountry();
guestQueryService.GetGuestsStatistics();

employeeQueryService.GetEmployeesByPosition();
employeeQueryService.GetNewestEmployee();
employeeQueryService.GetEmployeesStatistics();
employeeQueryService.GetEmployeesSortedByHireDate();

reservationQueryService.GetActiveReservations();
reservationQueryService.GetReservationWithGuest();
reservationQueryService.GetReservationsStatistics();
reservationQueryService.GetAverageGuestCount();


serviceQueryService.GetAvailableServices();
serviceQueryService.GetMostExpensiveService();
serviceQueryService.GetServicesStatistics();
serviceQueryService.GetServicesSortedByPrice();


cleaningQueryService.GetScheduledCleanings();
cleaningQueryService.GetCleaningWithDetails();
cleaningQueryService.GetCleaningsStatistics();


paymentQueryService.GetSuccessfulPayments();
paymentQueryService.GetPaymentsSummary();
paymentQueryService.GetPaymentsByMethod();
