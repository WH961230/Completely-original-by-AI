using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 炼金锅-制作
    /// 炼金锅接收食材后开始制作菜品
    /// </summary>
    
    public class Behaviour_Event_CauldronCook : Behaviour {

        public Behaviour_Event_CauldronCook(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
