using EchoGame.Gameplay.Actors;
using UnityEngine;

namespace EchoGame.Gameplay.Echo
{
    /// <summary>
    /// The solid top of an echo (GDD 4.5): a thin kinematic body on its own GameObject that follows
    /// the echo's head. Wren and younger echoes land on it; nothing can push it, so standing on
    /// an echo never changes the echo's own path. Who may land on it is decided each tick by
    /// EchoPlatformRules. Created by EchoController, shown and hidden together with its echo.
    /// Runs after the motors (100) have set this tick's velocity, so it moves with the echo
    /// during the same physics step.
    /// </summary>
    [DefaultExecutionOrder(110)]
    public class EchoPlatform : MonoBehaviour, IMovingGround
    {
        private const string PlatformLayerName = "EchoPlatform";

        private CharacterMotor _owner;
        private Rigidbody2D _body;
        private BoxCollider2D _collider;
        private Vector2 _offset;

        /// <summary>Velocity the platform moved with in the last physics step.</summary>
        public Vector2 Velocity { get; private set; }

        public Collider2D Collider => _collider;

        /// <summary>Height of the standing surface.</summary>
        public float Top => _collider.bounds.max.y;

        /// <summary>Builds a hidden platform as wide as the owner's body, flush with the top of its head.</summary>
        public static EchoPlatform Create(CharacterMotor owner, BoxCollider2D ownerBody, float thickness)
        {
            var go = new GameObject($"{owner.name}_Platform");
            go.SetActive(false);
            go.transform.SetParent(owner.transform.parent, false);

            int layer = LayerMask.NameToLayer(PlatformLayerName);
            if (layer < 0)
            {
                Debug.LogError($"Layer '{PlatformLayerName}' is missing (Project Settings > Tags and Layers).", owner);
            }
            else
            {
                go.layer = layer;
            }

            var platform = go.AddComponent<EchoPlatform>();
            platform._owner = owner;

            platform._body = go.AddComponent<Rigidbody2D>();
            platform._body.bodyType = RigidbodyType2D.Kinematic;
            platform._body.interpolation = RigidbodyInterpolation2D.Interpolate;

            Vector2 scale = owner.transform.lossyScale;
            Vector2 bodySize = Vector2.Scale(ownerBody.size, scale);
            platform._collider = go.AddComponent<BoxCollider2D>();
            platform._collider.size = new Vector2(bodySize.x, thickness);
            platform._offset = Vector2.Scale(ownerBody.offset, scale)
                + new Vector2(0f, (bodySize.y - thickness) * 0.5f);

            return platform;
        }

        /// <summary>Teleports onto the owner's head, e.g. right after the echo restarted its replay.</summary>
        public void SnapToOwner()
        {
            Vector2 position = _owner.Position + _offset;
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            _body.position = position;
            Velocity = _owner.Velocity;
        }

        private void FixedUpdate()
        {
            // Aim for where the owner will be after this step. If the owner hits something,
            // the platform is off for this one step and catches up on the next.
            Velocity = _owner.Velocity;
            _body.MovePosition(_owner.Position + _offset + Velocity * Time.fixedDeltaTime);
        }
    }
}
