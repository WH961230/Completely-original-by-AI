using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 顾客-离店
    /// 顾客用餐完毕后离开
    /// </summary>
    
    public class Behaviour_Event_CustomerLeave : Behaviour {

        public Behaviour_Event_CustomerLeave(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
