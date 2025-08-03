using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static Action onClick = null;
    public static Action<Creature> onUpdateStatus = null;
    public static Action<bool> onSelectCreature = null;
    public static UIManager instance { get; private set; }

    [SerializeField] private Text name_text, happiness_text;

    private void Awake() {
        instance = this;
        onUpdateStatus = ShowCurrentCreature;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            OnClickCurrentCreature();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow)) { OnSwitchSelectCreature(true); }
        if (Input.GetKeyDown(KeyCode.LeftArrow)) { OnSwitchSelectCreature(false); }
    }

    public void OnClickCurrentCreature() {
        if (onClick != null)
            onClick.Invoke();
    }

    public void OnSwitchSelectCreature(bool nextRight) {
        onSelectCreature.Invoke(nextRight);
    }

    public void ShowCurrentCreature(Creature creature) {
        //name_text.text = creature.name;
        //happiness_text.text = creature.Happiness.ToString();
        Debug.Log($"Name : {creature.name}");
        Debug.Log($"Happiness : {creature.Happiness}");
    }

}
