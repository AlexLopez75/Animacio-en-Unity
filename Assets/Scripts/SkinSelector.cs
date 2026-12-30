using TMPro;
using UnityEngine;

public class SkinSelector : MonoBehaviour
{
    [SerializeField] private SkinData[] skins;
    [SerializeField] private Transform player;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private TMP_Text skinNameText;
    [SerializeField] private GameObject skinsPanel;
    [SerializeField] private GameObject confirmButton;

    private GameObject currentOutfit;
    private bool isConfirmed = false;

    private void Start()
    {
        SelectSkin(0); // first skin: Base
    }

    public void Confirm()
    {
        isConfirmed = true;
        playerAnimator.SetTrigger("Confirm");

        skinsPanel.SetActive(false);
        confirmButton.SetActive(false);
    }

    public void SelectSkin(int index)
    {
        if (isConfirmed)
        {
            return;
        }

        if (index < 0 || index >= skins.Length)
        {
            return;
        }

        if (currentOutfit != null)
        {
            currentOutfit.SetActive(false);
            currentOutfit = null;
        }

        SkinData skin = skins[index];
        if (skin.outfitName != "")
        {
            currentOutfit = player.Find(skin.outfitName).gameObject;
            currentOutfit.SetActive(true);
        }

        skinNameText.text = skin.skinName;
    }

}
