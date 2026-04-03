using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 采集者-待命
    /// 采集者仆从待机状态
    /// </summary>
    
    public class Behaivour_Event_HarvesterIdle : Behaviour {

        public Behaivour_Event_HarvesterIdle(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
