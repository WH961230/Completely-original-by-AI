using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 交付台-交付
    /// 交付台将菜品交给顾客
    /// </summary>
    
    public class Behaviour_Event_CounterDeliver : Behaviour {

        public Behaviour_Event_CounterDeliver(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
