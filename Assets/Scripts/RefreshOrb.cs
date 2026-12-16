using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class RefreshOrb : MonoBehaviour
{
    public bool RespawnFlag = true;
    public float RespawnTime = 3f;

    private bool _isHit = false;
    private float _respawnTimer = 0f;
    private MeshRenderer _mesh;
    private SphereCollider _collider;

    void Awake()
    {
        _mesh = GetComponent<MeshRenderer>();
        _collider = GetComponent<SphereCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (_isHit) return;

        GameObject hit = other.gameObject;
        if (hit.CompareTag("Player"))
        {
            // We hit the player, give them a refresh and delete yourself
            PlayerController player = hit.GetComponent<PlayerController>();
            if (player == null) return;

            _isHit = true;
            player.RefreshAirUses();

            if (!RespawnFlag)
            {
                Destroy(gameObject);
            }
            else
            {
                _mesh.enabled = false;
                _collider.enabled = false;
            }
        }
    }

    void Update()
    {
        if (_isHit && RespawnFlag)
        {
            _respawnTimer += Time.deltaTime;
            if (_respawnTimer >= RespawnTime)
            {
                _isHit = false;
                _respawnTimer = 0f;
                _mesh.enabled = true;
                _collider.enabled = true;
            }
        }
    }
}
