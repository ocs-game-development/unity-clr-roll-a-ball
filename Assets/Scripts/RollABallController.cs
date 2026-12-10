using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RollABallController : MonoBehaviour
{
    enum State { Title, Playing, Won, Lost }
    
    [SerializeField] Transform camTarget;
    [SerializeField] Text scoreText, timerText;
    Image timerDialFill;
    Image timerDialBack;
    Text healthText;
    Sprite timerDialSprite;
    const float RunTimeLimit=60f;
    const int MaxDurability=3;
    [SerializeField] GameObject titlePanel, winPanel, losePanel, touchControls;
    [SerializeField] Button startButton, restartWinButton, restartLoseButton;
    
    
    [SerializeField] ParticleSystem pickupBurst;
    [SerializeField] ParticleSystem stunEffect;
    Renderer playerRenderer;
    MaterialPropertyBlock playerColorBlock;
    int playerColorProperty, playerEmissionProperty;
    Color originalPlayerColor, originalPlayerEmission;
    bool hasOriginalPlayerColor, hasOriginalPlayerEmission;

    Rigidbody rb;
    State state = State.Title;
    int score;
    float elapsedTime;
    int totalPickups;
    float timeLeft=RunTimeLimit;
    int durability=MaxDurability;
    float stunRemaining;
    float stunBlinkTimer;
    bool stunTintVisible;
    Vector2 touch;

    public void SetCameraTarget(Transform target) { camTarget = target; }

    public void SetTouchDirection(Vector2 direction, bool pressed)
    {
        touch = Vector2.ClampMagnitude(touch + (pressed ? direction : -direction), 1f);
    }

    void Awake()
    {
        rb=GetComponent<Rigidbody>();
        timerDialFill=GameObject.Find("Timer Dial Fill")?.GetComponent<Image>();timerDialBack=GameObject.Find("Timer Dial Back")?.GetComponent<Image>();healthText=GameObject.Find("Health")?.GetComponent<Text>();if(timerDialFill){timerDialSprite=CreateTimerDialSprite();timerDialFill.sprite=timerDialSprite;timerDialFill.type=Image.Type.Filled;timerDialFill.fillMethod=Image.FillMethod.Radial360;timerDialFill.fillOrigin=(int)Image.Origin360.Top;timerDialFill.fillClockwise=false;}if(timerDialBack&&timerDialSprite)timerDialBack.sprite=timerDialSprite;
        playerRenderer=GetComponent<Renderer>();playerColorBlock=new MaterialPropertyBlock();
        if(playerRenderer&&playerRenderer.sharedMaterial){playerColorProperty=Shader.PropertyToID(playerRenderer.sharedMaterial.HasProperty("_BaseColor")?"_BaseColor":"_Color");originalPlayerColor=playerRenderer.sharedMaterial.GetColor(playerColorProperty);hasOriginalPlayerColor=true;if(playerRenderer.sharedMaterial.HasProperty("_EmissionColor")){playerEmissionProperty=Shader.PropertyToID("_EmissionColor");originalPlayerEmission=playerRenderer.sharedMaterial.GetColor(playerEmissionProperty);hasOriginalPlayerEmission=true;}}
        rb.isKinematic=true;
        Time.timeScale=1f;
        if(startButton) startButton.onClick.AddListener(StartRun);
        if(restartWinButton) restartWinButton.onClick.AddListener(Restart);
        if(restartLoseButton) restartLoseButton.onClick.AddListener(Restart);
        SetState(State.Title);
    }

    void LateUpdate()
    {
        if(camTarget) camTarget.position=transform.position+Vector3.up*.25f;
    }

    void Update()
    {
        if(state==State.Playing)
        {
            elapsedTime+=Time.deltaTime;
            timeLeft-=Time.deltaTime;
            if(timeLeft<=0f){timeLeft=0f;RefreshHud();End(false);return;}
            RefreshHud();
            if(stunRemaining>0f)
            {
                stunRemaining-=Time.deltaTime;stunBlinkTimer+=Time.deltaTime;
                if(stunBlinkTimer>=.12f){stunBlinkTimer=0f;stunTintVisible=!stunTintVisible;if(stunTintVisible)SetPlayerTint(new Color(.95f,.25f,.31f,1f));else RestorePlayerColor();}
                if(stunRemaining<=0f){stunRemaining=0f;stunBlinkTimer=0f;stunTintVisible=false;if(state==State.Playing)rb.isKinematic=false;RestorePlayerColor();}
            }
        }
        var keyboard=Keyboard.current;
        if(keyboard==null) return;
        if(keyboard.rKey.wasPressedThisFrame && (state==State.Won || state==State.Lost)) Restart();
    }

    Vector2 ReadMove()
    {
        var keyboard=Keyboard.current;
        float x=0f,z=0f;
        if(keyboard!=null)
        {
            if(keyboard.leftArrowKey.isPressed||keyboard.aKey.isPressed)x--;
            if(keyboard.rightArrowKey.isPressed||keyboard.dKey.isPressed)x++;
            if(keyboard.downArrowKey.isPressed||keyboard.sKey.isPressed)z--;
            if(keyboard.upArrowKey.isPressed||keyboard.wKey.isPressed)z++;
        }
        return Vector2.ClampMagnitude(new Vector2(x,z)+touch,1f);
    }

    void FixedUpdate()
    {
        if(state!=State.Playing||stunRemaining>0f)return;
        Vector2 move=ReadMove();
        rb.AddForce(new Vector3(move.x,0f,move.y)*18f,ForceMode.Acceleration);
        Vector3 velocity=new Vector3(rb.linearVelocity.x,0f,rb.linearVelocity.z);
        if(velocity.magnitude>8f)
        {
            velocity=velocity.normalized*8f;
            rb.linearVelocity=new Vector3(velocity.x,rb.linearVelocity.y,velocity.z);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(state!=State.Playing||!other.name.StartsWith("Pickup_"))return;
        if(pickupBurst){pickupBurst.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);pickupBurst.transform.position=other.transform.position;pickupBurst.Play(true);}
        score++;
        Destroy(other.gameObject);
        RefreshHud();
        if(totalPickups>0&&score>=totalPickups)End(true);
    }

    void StartRun()
    {
        Time.timeScale=1f;
        score=0;elapsedTime=0f;timeLeft=RunTimeLimit;durability=MaxDurability;totalPickups=0;var group=GameObject.Find("Collectibles");if(group){foreach(Transform item in group.transform)if(item.name.StartsWith("Pickup_"))totalPickups++;}stunRemaining=0f;stunBlinkTimer=0f;stunTintVisible=false;RestorePlayerColor();
        rb.isKinematic=false;rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;
        SetState(State.Playing);
    }

    void SetPlayerTint(Color color)
    {
        if(!playerRenderer||!hasOriginalPlayerColor)return;
        playerRenderer.GetPropertyBlock(playerColorBlock);playerColorBlock.SetColor(playerColorProperty,color);if(hasOriginalPlayerEmission)playerColorBlock.SetColor(playerEmissionProperty,color*1.6f);playerRenderer.SetPropertyBlock(playerColorBlock);
    }

    void RestorePlayerColor(){if(!playerRenderer||!hasOriginalPlayerColor)return;playerRenderer.GetPropertyBlock(playerColorBlock);playerColorBlock.SetColor(playerColorProperty,originalPlayerColor);if(hasOriginalPlayerEmission)playerColorBlock.SetColor(playerEmissionProperty,originalPlayerEmission);playerRenderer.SetPropertyBlock(playerColorBlock);}

    public void ApplyProjectileHit(float duration)
    {
        if(state!=State.Playing)return;
        durability=Mathf.Max(0,durability-1);RefreshHud();
        if(durability==0){End(false);return;}
        ApplyStun(duration);
    }

    public void ApplyStun(float duration)
    {
        if(state!=State.Playing||stunRemaining>0f||duration<=0f)return;
        stunRemaining=duration;stunBlinkTimer=0f;stunTintVisible=true;SetPlayerTint(new Color(.95f,.25f,.31f,1f));
        rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;rb.isKinematic=true;
        if(stunEffect){stunEffect.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);stunEffect.transform.position=transform.position;stunEffect.Play(true);}
    }

    public void GameOver(){if(state==State.Playing)End(false);}

    void End(bool won)
    {
        Time.timeScale=1f;
        stunRemaining=0f;stunBlinkTimer=0f;stunTintVisible=false;RestorePlayerColor();
        rb.linearVelocity=Vector3.zero;rb.angularVelocity=Vector3.zero;rb.isKinematic=true;
        if(!won&&losePanel){var labels=losePanel.GetComponentsInChildren<Text>(true);foreach(var label in labels)if(label.name=="Message"){label.text=durability==0?"HULL BREACHED  |  THREE HITS":"TIME UP";break;}}
        if(won&&winPanel){var labels=winPanel.GetComponentsInChildren<Text>(true);foreach(var label in labels)if(label.name=="Message"){label.text="ALL PICKUPS COLLECTED  |  TIME "+FormatTime(elapsedTime);break;}}
        SetState(won?State.Won:State.Lost);
    }

    void Restart()
    {
        Time.timeScale=1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SetState(State next)
    {
        state=next;
        if(titlePanel)titlePanel.SetActive(state==State.Title);
        if(winPanel)winPanel.SetActive(state==State.Won);
        if(losePanel)losePanel.SetActive(state==State.Lost);
        if(touchControls)touchControls.SetActive(state==State.Playing);
        RefreshHud();
    }

    Sprite CreateTimerDialSprite(){const int size=128;var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);tex.name="Runtime Timer Dial Circle";var pixels=new Color[size*size];for(int y=0;y<size;y++)for(int x=0;x<size;x++){float dx=(x+.5f)/size-.5f,dy=(y+.5f)/size-.5f;float edge=Mathf.Clamp01((.49f-Mathf.Sqrt(dx*dx+dy*dy))*size);pixels[y*size+x]=new Color(1f,1f,1f,edge);}tex.SetPixels(pixels);tex.Apply();return Sprite.Create(tex,new Rect(0,0,size,size),new Vector2(.5f,.5f),size);}

    string FormatTime(float seconds){int minutes=Mathf.FloorToInt(seconds/60f);float remainder=seconds-minutes*60f;return minutes.ToString("00")+":"+remainder.ToString("00.00");}

    void RefreshHud()
    {
        if(scoreText)scoreText.text="ORB  "+score.ToString("00")+" / 12";
        if(timerText)timerText.text="TIME  "+Mathf.CeilToInt(Mathf.Max(0f,timeLeft)).ToString("00");
        if(timerDialFill){timerDialFill.fillAmount=Mathf.Clamp01(timeLeft/RunTimeLimit);timerDialFill.color=timeLeft<=20f?new Color(1f,.28f,.25f,1f):timeLeft<=45f?new Color(1f,.69f,.24f,1f):new Color(.25f,.82f,.72f,1f);}
        if(healthText)healthText.text="HULL  "+durability+" / "+MaxDurability;
    }

    void OnDestroy(){Time.timeScale=1f;}
}