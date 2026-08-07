using Plugin.LocalNotification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetPedia
{
    public static class NotificationDateTime
    {
        // Запланировать уведомление на определенное время
        public static async Task ScheduleNotification(TimeSpan time, string title, string message, int notificationId = 100)
        {
            var notifyTime = DateTime.Today.Add(time);

            // Если время уже прошло сегодня, планируем на завтра
            if (notifyTime <= DateTime.Now)
            {
                notifyTime = notifyTime.AddDays(1);
            }

            var notification = new NotificationRequest
            {
                NotificationId = notificationId,
                Title = title,
                Description = message,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyTime,
                    NotifyRepeatInterval = TimeSpan.FromDays(1) // Повторять каждый день
                }
            };

            await LocalNotificationCenter.Current.Show(notification);
        }

        // Отменить уведомление
        public static void CancelNotification(int notificationId)
        {
            LocalNotificationCenter.Current.Cancel(notificationId);
        }

        // Отменить все уведомления
        public static void CancelAllNotifications()
        {
            LocalNotificationCenter.Current.CancelAll();
        }

        // Получить список запланированных уведомлений
        public static async Task<List<NotificationRequest>> GetPendingNotifications()
        {
            return (List<NotificationRequest>)await LocalNotificationCenter.Current.GetPendingNotificationList();
        }
    }
}
