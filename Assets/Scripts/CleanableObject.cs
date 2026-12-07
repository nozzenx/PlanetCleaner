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

        _health -= Time.deltaTime * PlayerInteraction.Instance.CleanPower;

        Shrink();

        if (_health > 0) return;

        Cleaned();
    }

    private void SetEffects(bool play)
    {
        if (play == cleanParticle.isPlaying) return;

        if (play) cleanParticle.Play();
        else cleanParticle.Stop();

        if (play) cleanAudio.Play();
        else cleanAudio.Stop();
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
        Inventory.Instance.Add(data);
        CleanableSpawner.Instance.ObjectCleaned();
        Destroy(gameObject);
    }
}
