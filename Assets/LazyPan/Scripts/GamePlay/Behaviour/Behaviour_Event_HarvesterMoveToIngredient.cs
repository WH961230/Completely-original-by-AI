using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 采集者-前往采集点
    /// 采集者仆从自动行走到指定采集点取食材
    /// </summary>
    
    public class Behaviour_Event_HarvesterMoveToIngredient : Behaviour {

        public Behaviour_Event_HarvesterMoveToIngredient(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
