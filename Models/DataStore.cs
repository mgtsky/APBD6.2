namespace APBD6._2.Models;

public static class DataStore
{
    public static List<Room> Rooms = new List<Room>
    {
        new Room { Id = 1, Name = "Room A1", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Room B1", BuildingCode = "B", Floor = 2, Capacity = 30, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Room C1", BuildingCode = "C", Floor = 3, Capacity = 15, HasProjector = true, IsActive = false },
        new Room { Id = 4, Name = "Room A2", BuildingCode = "A", Floor = 1, Capacity = 50, HasProjector = true, IsActive = true }
    };

    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Anna", Topic = "REST", Date = new DateTime(2026,5,10), StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(12,0,0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Jan", Topic = "HTTP and REST Workshop", Date = new DateTime(2026,5,11), StartTime = new TimeSpan(9,0,0), EndTime = new TimeSpan(11,0,0), Status = "planned" }
    };
}