using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference.Interfaces;

namespace TSM_Reflow
{
    public class Subject : ISubject3
    {
        private static Subject sub;
        private Subject() { }
        public static Subject GetInstance() {
            if (sub == null) {
                lock (typeof( Subject )) {
                    sub = new Subject();
                }
            }
            return sub;
        }

        private List<IObserver3> obs = new List<IObserver3>();

        private bool isAlarmOccurred = false;
        public bool IsAlarmOccur {
            get {
                return isAlarmOccurred;
            }
        }
        private bool isStandbyChanged = false;
        public bool IsStandby {
            get {
                return isStandbyChanged;
            }
        }
        private string occurredAlarmCode = string.Empty;
        public string ALCD {
            get {
                return occurredAlarmCode;
            }
        }

        public void AddObserver(IObserver3 o) {
            obs.Add( o );
        }

        public void DelObserver(IObserver3 o) {
            obs.Remove( o );
        }

        public void NotifyObserver() {
            foreach (var o in obs) {
                o.Update( this );
            }
        }

        public void SetState(bool state) {
            bool old = isStandbyChanged;
            isStandbyChanged = state;
            
            if (old != isStandbyChanged) {
                NotifyObserver();
            }
        }

        public void SetAlarm(bool occur, string alcd) {
            isAlarmOccurred = occur;
            occurredAlarmCode = alcd;

            NotifyObserver();
        }
    }
}
