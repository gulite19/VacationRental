using System;
using System.Collections.Generic;
using System.Text;
using VacationRental.Domain.Common;

namespace VacationRental.Domain.Reservations
{
    public class Reservation
    {
        public Guid Id { get; private set; }
        public Guid PropertyId { get; private set; }
        public DateRange Stay { get; private set; }
        public int GuestCount { get; private set; }
        public decimal TotalPrice { get; private set; }
        public ReservationStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Reservation() { } // 给 EF Core 用

        private Reservation(
            Guid propertyId,
            DateRange stay,
            int guestCount,
            decimal totalPrice)
        {
            Id = Guid.NewGuid();
            PropertyId = propertyId;
            Stay = stay;
            GuestCount = guestCount;
            TotalPrice = totalPrice;
            Status = ReservationStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// 创建预订（唯一入口）
        /// </summary>
        public static Reservation Create(
            Guid propertyId,
            DateRange stay,
            int guestCount,
            decimal totalPrice)
        {
            if (guestCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(guestCount));

            if (stay.From >= stay.To)
                throw new ArgumentException("Invalid stay range");

            return new Reservation(propertyId, stay, guestCount, totalPrice);
        }

        /// <summary>
        /// 支付成功后确认预订
        /// </summary>
        public void Confirm()
        {
            if (Status != ReservationStatus.Pending)
                throw new InvalidOperationException(
                    $"Cannot confirm reservation in {Status} state");

            Status = ReservationStatus.Confirmed;
        }

        /// <summary>
        /// 取消预订
        /// </summary>
        public void Cancel()
        {
            if (Status == ReservationStatus.Cancelled)
                return;

            Status = ReservationStatus.Cancelled;
        }
    }
}
