using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System;
using TapBattle;

public class Soldier
{
    public static Action<string> OnSoldierKilled; // Delegate to notify Game1
    private static Random random = new Random();
    private Vector2 position;
    private Vector2 direction;
    private float speed;
    private int life;
    public string playerName;
    private int level;
    private Texture2D texture;
    private Color color;
    private Dictionary<string, (int currentCount, int totalDeployed, Color color)> statsTracker; // Simplified structure
    private GraphicsDevice graphicsDevice;
    private bool isAlive;
    bool deadOnce = false; // Flag to ensure event is triggered only once
    
    public Vector2 Position => position;
    public bool IsAlive => isAlive;
    private float centerProbability = 0.05f; //0.05 is default
    private float collisionProbability = 0.05f;
    private float collisionCenterProb = 0.9f; 
    private float attackProbability = 0.5f; 
    private float playerCheckProbability = 0.005f; 
    private float randomDirectionProb = 0.005f;
    private bool multiplePlayer = true;

    public Soldier(string playerName, int level, Vector2 startPosition, Color color, Texture2D texture, Dictionary<string, (int currentCount, int totalDeployed, Color color)> statsTracker, GraphicsDevice graphicsDevice)
    {
        this.playerName = playerName;
        this.level = level;
        this.position = startPosition;
        this.color = color;
        this.texture = texture;
        this.statsTracker = statsTracker;
        this.graphicsDevice = graphicsDevice;
        this.speed = 0.5f; //0.5 is the default speed
        this.life = 1;
        direction = GetRandomDirection();
        isAlive = true;
    }

    public void Update(GameTime gameTime, List<Soldier> soldiers)
    {
        try
        {
            playersCheck(soldiers);
            SoldierBehavior(soldiers);
            SoldierPhysics();
            AliveCheck();
        }
        catch (Exception ex)
        {
            // Handle or log the exception
            // For example, you could log the exception to the console or a file
            Console.WriteLine($"An error occurred during the update: {ex.Message}");
            // Optionally, log the stack trace for more details
            Console.WriteLine(ex.StackTrace);
        }
    }
    private void playersCheck(List<Soldier> soldiers)
    {
        if (random.NextDouble() < playerCheckProbability)
        {
            if (!IsEnemySoldiersPresent(soldiers))//if Solo
            {   //check if there is, then set that there is, for it not to check every time
                multiplePlayer = false;
            }
            else // If multiple, get the nearest soldier as a target
            {
                multiplePlayer = true;
            }
        }
        
    }
    private void SoldierBehavior(List<Soldier> soldiers)
    {
        Movements(soldiers);

        AvoidCollisions(soldiers); // avoid collision with team mates
        
        if (random.NextDouble() < collisionProbability)
        {
            CollideKill(soldiers);
        }
    }

    private void Movements(List<Soldier> soldiers)
    {
        position += direction * speed;
        if (multiplePlayer)
        {
            MovementWithEnemy(soldiers);
        }
        else
        {
            MovementWithoutEnemy(soldiers);
        }
    }
    private void SoldierPhysics()
    {
        KeepBound(); // keep the soldiers on the map
    }

    private void MovementWithoutEnemy(List<Soldier> soldiers)
    {
        //AvoidCollisions(soldiers); // avoid collision with team mates
        if (random.NextDouble() < centerProbability)
        {
            // Move towards the center of the screen
            direction = GetRandomDirectionNearCenter(100f);//nf edit the center circonference
        }
        else
        {
            // Wander randomly
            if (random.NextDouble() < randomDirectionProb)
            {
                direction = GetRandomDirection();
            }
        }
    }
    private Vector2 GetRandomDirectionNearCenter(float offsetRange)
    {
        var viewport = graphicsDevice.Viewport.Bounds;
        Vector2 center = new Vector2(viewport.Width / 2, viewport.Height / 4); // location of the circle. 2x2 is the center
        float offsetX = (float)(random.NextDouble() * 2 - 1) * offsetRange;
        float offsetY = (float)(random.NextDouble() * 2 - 1) * offsetRange;
        Vector2 randomNearCenter = center + new Vector2(offsetX, offsetY);
        Vector2 directionToRandomNearCenter = randomNearCenter - position;
        return Vector2.Normalize(directionToRandomNearCenter);
    }

    private void MovementWithEnemy(List<Soldier> soldiers)
    {
        Soldier nearestEnemy = GetNearestEnemy(soldiers);

        //if (nearestEnemy != null && random.NextDouble() < attackProbability)
        if (nearestEnemy != null && random.NextDouble() < attackProbability)
        {
            // Move towards the nearest enemy
            Vector2 directionToEnemy = nearestEnemy.Position - position;
            direction = Vector2.Normalize(directionToEnemy);
        }
        else if (nearestEnemy == null)
        {
            multiplePlayer = false;
        }
        else
        {
            // Wander randomly
            if (random.NextDouble() < randomDirectionProb)
            {
                direction = GetRandomDirection();
            }
        }
    }


    private void KeepBound()
    {
        var viewport = graphicsDevice.Viewport.Bounds;

        // Ensure position is within bounds
        position.X = MathHelper.Clamp(position.X, 0, viewport.Width - 1);
        position.Y = MathHelper.Clamp(position.Y, 0, viewport.Height - 1);

        // Check if the soldier is out of bounds and adjust position and direction
        if (position.X <= 0 || position.X >= viewport.Width - 1)
        {
            // Correct position to ensure it's inside the viewport
            position.X = Math.Clamp(position.X, 0, viewport.Width - 1);

            // Reverse direction
            direction.X *= -1;
        }

        if (position.Y <= 0 || position.Y >= viewport.Height - 1)
        {
            // Correct position to ensure it's inside the viewport
            position.Y = Math.Clamp(position.Y, 0, viewport.Height - 1);

            // Reverse direction
            direction.Y *= -1;
        }
    }

    public void AvoidCollisions(List<Soldier> soldiers)
    {
        if (random.NextDouble() < collisionCenterProb)
        {
            float collisionDistance = 2f; // Adjust based on your soldier size

            foreach (var otherSoldier in soldiers)
            {
                if (otherSoldier == this || !otherSoldier.isAlive) continue; // Skip self and dead soldiers

                if (otherSoldier.playerName == this.playerName)
                {
                    float distance = Vector2.Distance(position, otherSoldier.Position);
                    if (distance < collisionDistance)
                    {
                        Vector2 bounceDirection = Vector2.Normalize(position - otherSoldier.Position);
                        direction = Vector2.Normalize(direction + bounceDirection);

                        position += bounceDirection * speed;
                        otherSoldier.position -= bounceDirection * speed;
                    }
                }
            }
        }
    }

    public void CollideKill(List<Soldier> soldiers)
    {
        float collisionDistance = 1f; // Adjust based on your soldier size

        foreach (var otherSoldier in soldiers)
        {
            if (otherSoldier == this || !otherSoldier.isAlive) continue; // Skip self and dead soldiers

            if (otherSoldier.playerName != this.playerName)
            {
                float distance = Vector2.Distance(position, otherSoldier.Position);
                if (distance < collisionDistance)
                {
                    this.isAlive = false;
                    //otherSoldier.isAlive = false;


                    //break;
                }
            }
        }
    }

    private Vector2 GetRandomDirection()
    {
        float angle = (float)(random.NextDouble() * Math.PI * 2);
        return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
    }

    private void AliveCheck()
    {
        if (!isAlive)
        {
            if (!deadOnce)
            {
                // Notify Game1 about the kill
                OnSoldierKilled?.Invoke(this.playerName);
                deadOnce = true;
            }
            return;
        }
        else
        {
            deadOnce = false; // Reset flag if soldier is alive
        }
    }
    private bool IsEnemySoldiersPresent(List<Soldier> soldiers)
    {
        foreach (var soldier in soldiers)
        {
            if (soldier != this && soldier.IsAlive && soldier.playerName != this.playerName)
            {
                return true; // Enemy soldier is present
            }
        }
        return false; // No enemy soldiers
    }
    private Soldier GetNearestEnemy(List<Soldier> soldiers)
    {
        Soldier nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (var soldier in soldiers)
        {
            if (soldier != this && soldier.IsAlive && soldier.playerName != this.playerName)
            {
                float distance = Vector2.Distance(position, soldier.Position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = soldier;
                }
            }
        }
        return nearestEnemy;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (isAlive)
        {
            spriteBatch.Draw(texture, position, null, color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f); // Scale down to half size
        }
    }
}
