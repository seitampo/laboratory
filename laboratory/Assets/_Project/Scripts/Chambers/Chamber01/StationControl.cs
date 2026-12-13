using UnityEngine;

namespace Lab
{
    public class StationControl : Interactable
    {
        public FillStation station;
        public bool valve;
        public override string Hint => !station.docked ? "" : valve ?
            $"Наполнить  ·  удерживайте     {station.docked.fill:P0}" : "Отсоединить";

        public override void Use(bool pressed)
        {
            if (valve) station.Fill();
            else if (pressed) station.Release();
        }
    }
}
