using UnityEngine;
using LazyPan;

namespace LazyPan {
    
    /// <summary>
    /// 炼金锅-完成
    /// 菜品制作完成，等待取餐
    /// </summary>
    
    public class Behaviour_Event_CauldronReady : Behaviour {

        public Behaviour_Event_CauldronReady(Entity entity, string behaviourSign) : base(entity, behaviourSign) {
        }

        public override void DelayedExecute() {
        }

        public override void Clear() {
            base.Clear();
        }
    }
}
