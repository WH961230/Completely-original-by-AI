using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 采集者-返回
    /// 采集者仆从返回采集点待命
    /// </summary>
    
    public class Behaviour_Event_HarvesterReturn : Behaviour {

        public Behaviour_Event_HarvesterReturn(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
