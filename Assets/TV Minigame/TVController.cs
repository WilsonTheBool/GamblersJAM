using Assets.TV_Minigame;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.Events;

public class TVController : MonoBehaviour
{

    public int curentVolume;

    public bool popupActive
    {
        get
        {
            return curentPopup != null;
        }
    }

    public TVPopup curentPopup;

    [SerializeField] TVPopup[] all_popups;
    [SerializeField] int[] volumeThersholds;

    private int curentIndex;

    public TVVolume TVVolume;

    public TVSpeaker speaker_0;
    public TVSpeaker speaker_1;

    public UnityEvent volumeUpdated;
    public UnityEvent maxVolumeAchived;

    public TVScreen screen;

    public GameObject remote;

    public GameObject nosignal;

    private void Start()
    {
        TVVolume.UpdateVolume(0);
    }

    public void VolumeUpButton()
    {
        if (popupActive) return;

        if (volumeThersholds[curentIndex] > curentVolume)
        {
            curentVolume++;

            TVVolume.UpdateVolume(curentVolume);

            speaker_0.UpdateAnim(curentVolume);
            speaker_1.UpdateAnim(curentVolume);

            volumeUpdated.Invoke();

            if (curentVolume == 11)
            {
                speaker_0.BreakDown();
                speaker_1.BreakDown();
                screen.gameObject.SetActive(false);

                for (int i = 0; i < remote.transform.childCount; i++)
                {
                    remote.transform.GetChild(i).gameObject.SetActive(false);
                }

                nosignal.SetActive(true);

                maxVolumeAchived.Invoke();
            }
        }
        else
        {
            OpenPopUp(all_popups[curentIndex]);
        }


    }

    public void OpenPopUp(TVPopup tVPopup)
    {
        curentPopup = tVPopup;
        tVPopup.gameObject.SetActive(true);
        tVPopup.CorrectAnswer.AddListener(PopUpCorrect);
        tVPopup.InCorrectAnswer.AddListener(PopUpInCorrect);
    }

    void PopUpCorrect()
    {
        curentIndex++;
        if(curentPopup != null)
        curentPopup.gameObject.SetActive(false);
        curentPopup = null;
    }

    void PopUpInCorrect()
    {
        if(curentPopup != null) 
        curentPopup.gameObject.SetActive(false);
        curentPopup = null;

        VolumeReset();
    }

    public void VolumeReset()
    {
        if(popupActive) return;

        curentIndex = 0;
        curentVolume = 0;
        volumeUpdated.Invoke();
        TVVolume.UpdateVolume(curentVolume);

        speaker_0.UpdateAnim(curentVolume);
        speaker_1.UpdateAnim(curentVolume);
    }

    public void VolumeDownButton()
    {
        if (popupActive) return;

        curentVolume--;

        if (curentVolume < 0) curentVolume = 0;
        volumeUpdated.Invoke(); 
        TVVolume.UpdateVolume(curentVolume);

        speaker_0.UpdateAnim(curentVolume);
        speaker_1.UpdateAnim(curentVolume);
    }

    public void LeftButton()
    {
        if (curentPopup != null)
        {
            curentPopup.Input_Left();
        }
    }

    public void RightButton()
    {
        if (curentPopup != null)
        {
            curentPopup.Input_Right();
        }
    }

    public void OkButton()
    {
        if (curentPopup != null)
        {
            curentPopup.Input_Ok();
        }
    }
}
