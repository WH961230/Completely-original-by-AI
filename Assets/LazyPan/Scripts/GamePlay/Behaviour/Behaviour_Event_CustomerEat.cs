using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 顾客-用餐
    /// 顾客取餐后用餐，增加满意度
    /// </summary>
    
    public class Behaviour_Event_CustomerEat : Behaviour {

        public Behaviour_Event_CustomerEat(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
