using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TapBattle
{
    public class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        SpriteFont defaultFont;
        List<Soldier> soldiers;
        Dictionary<string, (int currentCount, int totalDeployed, Color color)> statsTracker;
        Test test;
        DisplayText displayText;
        Rectangle inputBox;
        Texture2D soldierTexture;
        SpatialPartitioning partitioning;
        private List<Soldier> soldiersL = new List<Soldier>();
        private Dictionary<string, int> aliveSoldierCounts = new Dictionary<string, int>();
        private TimeSpan battleCheckInterval = TimeSpan.FromSeconds(3);
        private TimeSpan lastBattleCheckTime = TimeSpan.Zero;
        private List<string> logMessages = new List<string>();
        private const int MaxLogLines = 5;
        private TcpListener listener;
        private const int Port = 65432; // Adjust port number as needed
        private readonly object soldiersLock = new object();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            graphics.PreferredBackBufferWidth = 563;
            graphics.PreferredBackBufferHeight = 1000;
            graphics.IsFullScreen = false;
            Window.AllowUserResizing = true;
            IsMouseVisible = true;

            // Add the event handler for resizing
            Window.ClientSizeChanged += OnResize;
        }

        private void OnResize(object sender, EventArgs e)
        {
            graphics.PreferredBackBufferWidth = Window.ClientBounds.Width;
            graphics.PreferredBackBufferHeight = Window.ClientBounds.Height;
            graphics.ApplyChanges();

            // Update any game elements that depend on the window size here
            // For example, if you have a camera or UI elements that need to be adjusted
        }

        protected override void Initialize() //DisplayText.DeploySoldier = DeploySoldier;
        {
            base.Initialize();
            soldiers = new List<Soldier>();
            statsTracker = new Dictionary<string, (int currentCount, int totalDeployed, Color color)>();

            // Assign specific colors to specific players
            statsTracker["jdj81341"] = (0, 0, new Color(255, 140, 0));
            statsTracker["_jp0512"] = (0, 0, Color.Red);
            statsTracker["rn_tonic"] = (0, 0, Color.Fuchsia);
            statsTracker["atejecca"] = (0, 0, Color.Yellow);
            statsTracker["tiramikuziii"] = (0, 0, Color.Cyan);
            statsTracker["mikozelle"] = (0, 0, Color.Pink);

            test = new Test(this);
            displayText = new DisplayText(defaultFont, statsTracker);
            partitioning = new SpatialPartitioning(100); // Cell size of 100

            // Subscribe to the soldier killed event
            Soldier.OnSoldierKilled += (playerName) =>
            {
                displayText.CountAliveSoldiers(soldiers);
            };

            // Assign the delegate
            DisplayText.DeploySoldier = DeploySoldier;

            // Start listening for socket connections
            StartSocketListener();
        }

        private void StartSocketListener()
        {
            listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();
            Task.Run(() => AcceptClients());
        }

        private async Task AcceptClients()
        {
            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                Task.Run(() => HandleClient(client));
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            using (var stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                while (client.Connected)
                {
                    var message = await reader.ReadLineAsync();
                    if (message != null)
                    {
                        DisplayLog(message);
                    }
                }
            }
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            defaultFont = Content.Load<SpriteFont>("Consolas");
            soldierTexture = CreateSoldierTexture();
        }

        private Texture2D CreateSoldierTexture()
        {
            int size = 40;
            Texture2D originalTexture = Content.Load<Texture2D>("heart");
            RenderTarget2D resizedTexture = new RenderTarget2D(GraphicsDevice, size, size);
            GraphicsDevice.SetRenderTarget(resizedTexture);
            GraphicsDevice.Clear(Color.Transparent);

            spriteBatch.Begin();
            spriteBatch.Draw(originalTexture, new Rectangle(0, 0, size, size), Color.White);
            spriteBatch.End();

            GraphicsDevice.SetRenderTarget(null);
            return resizedTexture;
        }

        protected override void Update(GameTime gameTime)
        {
            try
            {
                var keyboardState = Keyboard.GetState();
                if (keyboardState.IsKeyDown(Keys.Escape)) Exit();
                HandleInput();

                partitioning.Clear();
                foreach (var soldier in soldiers)
                {
                    partitioning.AddSoldier(soldier);
                }

                Parallel.ForEach(soldiers, soldier =>
                {
                    soldier.Update(gameTime, soldiers);
                });

                CleanUpDeadSoldiers();
                base.Update(gameTime);
            }
            catch (Exception ex)
            {
                DisplayLog($"An error occurred during the update: {ex.Message}");
            }
        }

        private void CleanUpDeadSoldiers()
        {
            soldiers = soldiers.Where(s => s.IsAlive).ToList();
        }

        private void HandleInput()
        {
            var mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed && inputBox.Contains(mouseState.Position))
            {
                // Input box activation logic if needed
            }

            var keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Enter))
            {
                // Enter key handling logic if needed
            }
            else
            {
                foreach (var key in keyboardState.GetPressedKeys())
                {
                    test.HandleKeyPress(key);
                }
            }
        }

        public void DisplayLog(string message)
        {
            displayText.DisplayLog(message);
        }

        public void DeploySoldier(string playerName, int deployNumber, int level)
        {
            const int MaxSoldiersPerPlayer = 1000;
            int currentSoldierCount = soldiers.Count(s => s.playerName == playerName);
            int deployableNumber = Math.Min(deployNumber, MaxSoldiersPerPlayer - currentSoldierCount);

            if (deployableNumber <= 0)
            {
                DisplayLog($"{playerName} cannot send more Hearts. Maximum allowed: {MaxSoldiersPerPlayer}.");
                return;
            }

            var startPos = Utils.GetRandomStartAny(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            displayText.IncreaseDeployCount(playerName, deployNumber);

            var color = statsTracker[playerName].color;

            for (int i = 0; i < deployableNumber; i++)
            {
                soldiers.Add(new Soldier(playerName, level, startPos, color, soldierTexture, statsTracker, GraphicsDevice));
            }

            if (deployNumber > deployableNumber)
            {
                DisplayLog($"{playerName} Send {deployableNumber} Hearts. But Max limit is 1000 per player");
            }
            else
            {
                DisplayLog($"{playerName} Send {deployableNumber} Hearts.");
            }
            displayText.CountAliveSoldiers(soldiers);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin();

            //displayText.DrawLogs(spriteBatch, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);
            displayText.DrawTop10(spriteBatch);

            DrawSoldiers(spriteBatch);

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawSoldiers(SpriteBatch spriteBatch)
        {
            List<Soldier> soldiersCopy;

            lock (soldiersLock)
            {
                try
                {
                    soldiersCopy = new List<Soldier>(soldiers);
                }
                catch (Exception ex)
                {
                    DisplayLog($"Exception while copying soldiers list: {ex.Message}");
                    soldiersCopy = new List<Soldier>();
                }
            }

            if (soldiersCopy != null)
            {
                foreach (var soldier in soldiersCopy)
                {
                    try
                    {
                        soldier.Draw(spriteBatch);
                    }
                    catch (Exception ex)
                    {
                        DisplayLog($"Exception while drawing soldier: {ex.Message}");
                    }
                }
            }
            else
            {
                DisplayLog("SoldiersCopy list is null.");
            }
        }
        public void RemoveMissingSoldiers()
        {
            lock (soldiersLock)
            {
                // Assuming your map boundaries are the viewport dimensions
                var mapBounds = new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height);

                // Remove soldiers not within the map bounds
                soldiers = soldiers.Where(s => mapBounds.Contains(s.Position)).ToList();

                // Update the statsTracker to reflect the new soldier count
                displayText.CountAliveSoldiers(soldiers);
            }
        }

        public void AddSoldier(Soldier soldier)
        {
            lock (soldiersLock)
            {
                soldiers.Add(soldier);
            }
        }

        public void RemoveSoldier(Soldier soldier)
        {
            lock (soldiersLock)
            {
                soldiers.Remove(soldier);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                listener?.Stop();
            }
            base.Dispose(disposing);
        }

    }
}
