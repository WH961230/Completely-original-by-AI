using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 采集者-放入食材
    /// 采集者仆从将食材放入炼金锅
    /// </summary>
    
    public class Behaviour_Event_HarvesterDeposit : Behaviour {

        public Behaviour_Event_HarvesterDeposit(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
