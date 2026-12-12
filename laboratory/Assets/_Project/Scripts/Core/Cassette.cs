using UnityEngine;
using UnityEngine.InputSystem;
namespace Lab
{
    public class Cassette : Interactable
    {
        public string id;
        public override string Hint => "Взять кассету";
        void Start(){ if(PlayerPrefs.HasKey(id))gameObject.SetActive(false); }
        public override void Use(bool pressed)
        {
            if(!pressed||PlayerPrefs.HasKey(id))return;
            PlayerPrefs.SetInt(id,1);PlayerPrefs.SetInt("cassettes",PlayerPrefs.GetInt("cassettes")+1);
            PlayerPrefs.Save();Sfx.Play("cassette");gameObject.SetActive(false);
        }
    }
}
