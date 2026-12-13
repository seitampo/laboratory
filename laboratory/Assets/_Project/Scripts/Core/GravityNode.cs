using UnityEngine;
namespace Lab
{
    public sealed class GravityNode : Interactable
    {
        public enum Kind { Field, Lift, Door, Reverse, Restore, Call }
        public Kind kind;
        public GravityManager manager;
        public PowerCell cell;
        public Transform cradle;
        public Renderer indicator;
        public Material on,off;
        bool Socket=>kind<=Kind.Door;
        public bool CanUseHeld=>!Socket || !cell;
        public override string Hint
        {
            get {
                if(Socket){
                    if(cell)return manager.Solved?"":"Извлечь батарею";
                    string label=kind==Kind.Field?"Поле":kind==Kind.Lift?"Подъёмник":"Шлюз";
                    return label+(manager.player.hand.Held?"  /  Вставить батарею":"  /  Нужна батарея");
                }
                if(kind==Kind.Call)return manager.liftPort.cell?"Вызвать подъёмник":"Нет питания";
                if(!manager.field.cell)return "Нет питания";
                return kind==Kind.Reverse?"Инвертировать поле":"Вернуть притяжение";
            }
        }
        public void Insert(PowerCell battery)
        {
            if(!Socket){Use(true);return;}
            if(cell)return;
            cell=battery;cell.dock=this;
            cell.Park(cradle,true);
            manager.Refresh();
        }
        public override void Use(bool pressed)
        {
            if(!pressed||manager.Solved)return;
            if(cell){manager.player.hand.Carry(cell);return;}
            if(Socket)return;
            if(kind==Kind.Call)manager.Call(transform.position.y>4);
            else manager.Flip(kind==Kind.Reverse);
        }
        public void LightUp(bool power)=>indicator.sharedMaterial=power?on:off;
    }
}
