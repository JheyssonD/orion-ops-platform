import { Injectable, signal } from '@angular/core';

export type NotificationType = 'success' | 'error' | 'warning' | 'info';

export interface Notification {
  id: string;
  type: NotificationType;
  title: string;
  message: string;
  instance?: string; // RFC 7807 instance
  duration?: number;
}

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private notificationsSignal = signal<Notification[]>([]);
  public notifications = this.notificationsSignal.asReadonly();

  public show(notification: Omit<Notification, 'id'>) {
    const id = Math.random().toString(36).substring(2, 9);
    const newNotification = { ...notification, id };
    
    this.notificationsSignal.update(prev => [...prev, newNotification]);

    if (notification.duration !== 0) {
      setTimeout(() => {
        this.remove(id);
      }, notification.duration || 5000);
    }
  }

  public success(title: string, message: string) {
    this.show({ type: 'success', title, message });
  }

  public error(title: string, message: string, instance?: string) {
    this.show({ type: 'error', title, message, instance, duration: 8000 });
  }

  public remove(id: string) {
    this.notificationsSignal.update(prev => prev.filter(n => n.id !== id));
  }
}
