using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 交付台-待命
    /// 交付台待机等待炼金锅出餐
    /// </summary>
    
    public class Behaviour_Event_CounterWait : Behaviour {

        public Behaviour_Event_CounterWait(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
