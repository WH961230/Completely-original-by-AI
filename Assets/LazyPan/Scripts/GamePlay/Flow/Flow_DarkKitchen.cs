using UnityEngine;
using LazyPan;

namespace LazyPan {
    public class Flow_DarkKitchen : Flow {
        private Comp UI_DarkKitchen;

        private Entity globalEntity;
        private Entity cauldronEntity;
        private Entity counterEntity;
        private Entity tableEntity;
        private Entity harvesterEntity;
        private Entity windowsTransparentEntity;
        private Entity quitGameEntity;
        private Entity cameraEntity;

        public override void Init(Flow baseFlow) {
            base.Init(baseFlow);
            ConsoleEx.Instance.ContentSave("flow", "暗黑厨房流程启动");

            UI_DarkKitchen = UI.Instance.Open("UI_DarkKitchen");

            // 全局管理
            globalEntity = Obj.Instance.LoadEntity("Obj_DarkKitchen_Global");
            // 炼金锅
            cauldronEntity = Obj.Instance.LoadEntity("Obj_DarkKitchen_Cauldron");
            // 交付台
            counterEntity = Obj.Instance.LoadEntity("Obj_DarkKitchen_Counter");
            // 餐桌
            tableEntity = Obj.Instance.LoadEntity("Obj_DarkKitchen_Table");
            // 采集者仆从
            harvesterEntity = Obj.Instance.LoadEntity("Obj_DarkKitchen_Harvester");
            // 桌面透明（仅运行时生效）
            windowsTransparentEntity = Obj.Instance.LoadEntity("Obj_Event_WindowsTransparent");
            // 退出游戏（ESC）
            quitGameEntity = Obj.Instance.LoadEntity("Obj_Input_QuitGame");
            // 摄像机
            cameraEntity = Obj.Instance.LoadEntity("Obj_Camera_Camera");
        }

        public override void Clear() {
            base.Clear();
            if (globalEntity != null) { Obj.Instance.UnLoadEntity(globalEntity); }
            if (cauldronEntity != null) { Obj.Instance.UnLoadEntity(cauldronEntity); }
            if (counterEntity != null) { Obj.Instance.UnLoadEntity(counterEntity); }
            if (tableEntity != null) { Obj.Instance.UnLoadEntity(tableEntity); }
            if (harvesterEntity != null) { Obj.Instance.UnLoadEntity(harvesterEntity); }
            if (windowsTransparentEntity != null) { Obj.Instance.UnLoadEntity(windowsTransparentEntity); }
            if (quitGameEntity != null) { Obj.Instance.UnLoadEntity(quitGameEntity); }
            if (cameraEntity != null) { Obj.Instance.UnLoadEntity(cameraEntity); }
            UI.Instance.Close("UI_DarkKitchen");
        }
    }
}
