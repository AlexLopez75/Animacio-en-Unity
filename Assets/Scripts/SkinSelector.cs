using TMPro;
using UnityEngine;
using static UnityEditor.SceneView;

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
    public SmoothCamera cameraMover;
    public Transform nextCameraView;

    private void Start()
    {
        SelectSkin(0);
    }

    public void Confirm()
    {
        isConfirmed = true;
        playerAnimator.SetTrigger("Confirm");

        skinsPanel.SetActive(false);
        confirmButton.SetActive(false);
        skinNameText.gameObject.SetActive(false);

        Debug.Log($"cameraMover={cameraMover} | nextCameraView={nextCameraView}");
        if (cameraMover != null && nextCameraView != null)
        {
            cameraMover.MoveToView(nextCameraView);
        }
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
