using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public enum IntroduceStage
{
    Default,
    WaitingForClickGrass,
    WaitingForClickGrassUp,
    WaitingForClickModelMove,
    ShowPanel,
    WaitingForHidePanel,
    WaitingForModelBack,
    WaitingForGrassBack,
    D6,
    D7,
    D8,
}

public class GameMgr : MonoBehaviour
{
    public static GameMgr instance;

    public GrassController grassController;
    public IntroduceStage myIntroduceStage;
    
    public RaycastHit _hit;
    private Transform grass;
    private Vector3 endPos;
    private Vector3 startPos;
    private Vector3 modelDefaultPos;
    private Vector3 grassDefaultPos;
    private Transform showModel;
    public Transform endPoint;
    public FirstPersonController firstPersonController;
    
    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        endPoint = PlayerMgr.instance.endTra;
        myIntroduceStage = IntroduceStage.WaitingForClickGrass;
    }

    // Update is called once per frame
    void Update()
    {
        if (myIntroduceStage == IntroduceStage.WaitingForClickGrass)
        {
            if (Input.GetMouseButtonDown(0))
            {
                var ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
                if (Physics.Raycast(ray, out _hit))
                {
                    if (_hit.transform.CompareTag("Grass"))
                    {
                        firstPersonController.enabled = false;
                        grass = _hit.transform;
                        grassDefaultPos = grass.position;
                        endPos = grass.position + Vector3.up * 2f;
                        myIntroduceStage = IntroduceStage.WaitingForClickGrassUp;
                        grassController = _hit.transform.GetComponent<GrassController>();
                        showModel = grassController.MyModel.transform;
                        modelDefaultPos = showModel.gameObject.transform.position;
                    }
                }
            }
        }
        else if (myIntroduceStage == IntroduceStage.WaitingForClickGrassUp)
        {
            if (Vector3.Distance(grass.position, endPos) > 0.1f)
            {
                grass.position = Vector3.Lerp(grass.position, endPos, 0.05f);
            }
            else
            {
                grass.position = endPos;
                myIntroduceStage = IntroduceStage.WaitingForClickModelMove;
            }
        }
        else if (myIntroduceStage == IntroduceStage.WaitingForClickModelMove)
        {
            if (Vector3.Distance(showModel.position, endPoint.position) > 1.1f)
            {
                showModel.position = Vector3.Lerp(showModel.position, endPoint.position, 0.05f);
            }
            else
            {
                myIntroduceStage = IntroduceStage.ShowPanel;
            }
        }
        else if (myIntroduceStage == IntroduceStage.ShowPanel)
        {
            UIMgr.instance.introPanel.SetActive(true);
            var introuceText = showModel.GetComponent<IntroduceText>();
            if (introuceText != null)
            {
                //audioSource.PlayOneShot(introuceText.audioClip);
                UIMgr.instance.introText.text = introuceText.introstr;
            }
            myIntroduceStage = IntroduceStage.WaitingForHidePanel;
        }
        else if (myIntroduceStage == IntroduceStage.WaitingForHidePanel)
        {
            if (Input.GetMouseButtonDown(1))
            {
                UIMgr.instance.introPanel.SetActive(false);
                myIntroduceStage = IntroduceStage.WaitingForModelBack;
            }
        }
        else if (myIntroduceStage == IntroduceStage.WaitingForModelBack)
        {
            if (Vector3.Distance(showModel.position, modelDefaultPos) > 0.1f)
            {
                showModel.position = Vector3.Lerp(showModel.position, modelDefaultPos, 0.05f);
            }
            else
            {
                showModel.position = modelDefaultPos;
                myIntroduceStage = IntroduceStage.WaitingForGrassBack;
            }
        }
        else if (myIntroduceStage == IntroduceStage.WaitingForGrassBack)
        {
            if (Vector3.Distance(grass.position, grassDefaultPos) > 0.1f)
            {
                grass.position = Vector3.Lerp(grass.position, grassDefaultPos, 0.05f);
            }
            else
            {
                grass.position = grassDefaultPos;
                myIntroduceStage = IntroduceStage.WaitingForClickGrass;
                firstPersonController.enabled = true;

            }
        }
    }

}
