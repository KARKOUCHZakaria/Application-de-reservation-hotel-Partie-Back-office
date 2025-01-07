// ViewModels/HomeViewModel.cs
using System;
using System.Linq;
using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using WpfApp3.Data;
using WpfApp3.Models;
using WpfApp3.Models.enums;
using HotelApi.Models;

namespace WpfApp3.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly AdminHotelDbContext _context;

        public int TotalCustomers { get; private set; }
        public int TotalRooms { get; private set; }
        public int ActiveReservations { get; private set; }
        public int AvailableRooms { get; private set; }
        public int TotalEmployees { get; private set; }

        public ObservableCollection<RoomTypeStats> PopularRoomTypes { get; private set; }
        public ObservableCollection<Reservation> RecentReservations { get; private set; }

        public HomeViewModel()
        {
            _context = new AdminHotelDbContext();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // Charger les statistiques de base
            TotalEmployees = _context.Employes.Count();
            TotalCustomers = _context.Clients.Count();
                TotalRooms = _context.Chambres.Count();
                 ActiveReservations = _context.Reservations
                      .Count(r => r.DateDepart >= DateTime.Today);
                  AvailableRooms = _context.Chambres.Count(r => r.statut==StatutChambre.Vide );

              // Charger les types de chambres populaires
              var popularRooms = _context.TypeChambres
                  .Select(rt => new RoomTypeStats
                  {
                      Name = rt.nomType,
                      BookingCount = rt.Chambres.SelectMany(r => r.Reservations).Count()
                  })
                  .OrderByDescending(rt => rt.BookingCount)
                  .Take(5)
                  .ToList();
              PopularRoomTypes = new ObservableCollection<RoomTypeStats>(popularRooms);

              // Charger les réservations récentes
              var recentReservations = _context.Reservations
                  .Include(r => r.client)
                  .Include(r => r.chambre)
                  .OrderByDescending(r => r.DateArrive)
                  .Take(5)
                  .ToList();
              RecentReservations = new ObservableCollection<Reservation>(recentReservations);
        }
    }

    public class RoomTypeStats
    {
        public string Name { get; set; }
        public int BookingCount { get; set; }
    }
}