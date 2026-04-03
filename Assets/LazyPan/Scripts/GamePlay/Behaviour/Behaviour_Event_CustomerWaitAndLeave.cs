using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 顾客-等待与离开
    /// 顾客到达后等待菜品，超时或获得菜品后离开
    /// </summary>
    
    public class Behaviour_Event_CustomerWaitAndLeave : Behaviour {

        public Behaviour_Event_CustomerWaitAndLeave(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
