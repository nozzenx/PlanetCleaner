using UnityEngine;

public class CleanableObject : Interactable
{
    [SerializeField] private CleanableData data;

    [SerializeField] private float minScale = 0.1f;

    [SerializeField] private ParticleSystem cleanParticle;

    [SerializeField] private AudioSource cleanAudio;

    private bool _isCleaning;

    private float _health;

    private Vector3 _startScale;

    private CleaningRobot _worker;

    public CleanableData Data => data;

    public bool IsFree => _worker == null;

    private void Awake()
    {
        _health = data.health;
        _startScale = transform.localScale;
        cleanAudio.clip = data.cleanSound;
        cleanAudio.loop = true;
    }

    public override void OnEnterInteractionZone()
    {
        _isCleaning = true;
    }

    public override void OnExitInteractionZone()
    {
        _isCleaning = false;
        SetEffects(false);
    }

    public void Claim(CleaningRobot robot)
    {
        _worker = robot;
    }

    public bool RobotClean(float power)
    {
        SetParticle(true);

        _health -= Time.deltaTime * power;

        Shrink();

        if (_health > 0) return false;

        Cleaned();
        return true;
    }

    private void Update()
    {
        Clean();
    }

    private void Clean()
    {
        if (!_isCleaning) return;

        bool hasSpace = Inventory.Instance.HasSpace(data.space);

        SetEffects(hasSpace);

        if (!hasSpace) return;

        PlayerAnimator.Instance.ReportCleaning();

        _health -= Time.deltaTime * PlayerInteraction.Instance.CleanPower;

        Shrink();

        if (_health > 0) return;

        Inventory.Instance.Add(data);
        Cleaned();
    }

    private void SetEffects(bool play)
    {
        SetParticle(play);

        if (play == cleanAudio.isPlaying) return;

        if (play) cleanAudio.Play();
        else cleanAudio.Stop();
    }

    private void SetParticle(bool play)
    {
        if (play == cleanParticle.isPlaying) return;

        if (play) cleanParticle.Play();
        else cleanParticle.Stop();
    }

    private void Shrink()
    {
        float ratio = _health / data.health;
        transform.localScale = Vector3.Lerp(Vector3.one * minScale, _startScale, ratio);
    }

    private void Cleaned()
    {
        _isCleaning = false;
        SetEffects(false);
        SoundPlayer.Instance.Play(data.completeSound);
        CleanableSpawner.Instance.ObjectCleaned();
        Destroy(gameObject);
    }
}
