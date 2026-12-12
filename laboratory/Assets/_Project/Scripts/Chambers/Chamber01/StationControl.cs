using UnityEngine;

namespace Lab
{
    public class StationControl : Interactable
    {
        public FillStation station;
        public bool valve;
        public override string Hint => !station.docked ? "" : valve ?
            $"Удерживайте для заправки · {station.docked.fill:P0}    /    E на кубе — разблокировать" : "Отсоединить";

        public override void Use(bool pressed)
        {
            if (valve) station.Fill();
            else if (pressed) station.Release();
        }
    }
}
