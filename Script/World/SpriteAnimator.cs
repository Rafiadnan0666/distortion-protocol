using UnityEngine;

namespace DistortionProtocol
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite[] idleSprites;
        [SerializeField] private Sprite[] walkSprites;
        [SerializeField] private float frameRate = 0.12f;

        private SpriteRenderer spriteRenderer;
        private float timer;
        private int frameIndex;
        private Sprite[] currentAnim;
        private bool isPlaying;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            PlayIdle();
        }

        private void Update()
        {
            if (!isPlaying || currentAnim == null || currentAnim.Length == 0) return;

            timer += Time.deltaTime;
            if (timer >= frameRate)
            {
                timer = 0f;
                frameIndex = (frameIndex + 1) % currentAnim.Length;
                spriteRenderer.sprite = currentAnim[frameIndex];
            }
        }

        public void PlayIdle()
        {
            if (currentAnim == idleSprites) return;
            currentAnim = idleSprites;
            frameIndex = 0;
            timer = 0f;
            isPlaying = idleSprites != null && idleSprites.Length > 0;
            if (isPlaying) spriteRenderer.sprite = idleSprites[0];
        }

        public void PlayWalk()
        {
            if (currentAnim == walkSprites) return;
            currentAnim = walkSprites;
            frameIndex = 0;
            timer = 0f;
            isPlaying = walkSprites != null && walkSprites.Length > 0;
            if (isPlaying) spriteRenderer.sprite = walkSprites[0];
        }

        public void Stop()
        {
            isPlaying = false;
        }

        public void SetSprite(Sprite sprite)
        {
            spriteRenderer.sprite = sprite;
            isPlaying = false;
        }
    }
}
