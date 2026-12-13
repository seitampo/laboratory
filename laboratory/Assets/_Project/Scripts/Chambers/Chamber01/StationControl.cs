using UnityEngine;

namespace Lab
{
    public class StationControl : Interactable
    {
        public FillStation station;
        public bool valve;
        public override string Hint {
            get {
                if(!station.docked||station.moving)return "";
                if(!valve)return "Сбросить груз";
                if(station.docked.fill>=station.Limit)return "Резервуар пуст  ·  сбросить груз";
                return $"Наполнять  ·  удерживайте     {station.docked.fill*1000:F0} / {station.capacity} л";
            }
        }
        public override void Use(bool pressed)
        {
            if(!station.docked||station.moving)return;
            if(valve&&station.docked.fill<station.Limit)station.Fill();
            else if(pressed)station.Release();
        }
    }
}
