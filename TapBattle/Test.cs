using Microsoft.Xna.Framework.Input;

namespace TapBattle
{
    public class Test
    {
        private Game1 game;

        public Test(Game1 game)
        {
            this.game = game;
        }

        public void HandleKeyPress(Keys key)
        {
            switch (key)
            {
                case Keys.D1:
                    game.DeploySoldier("JhoJoMi", 15, 1);
                    break;
                case Keys.D2:
                    game.DeploySoldier("Zorrem", 15, 1);
                    break;
                case Keys.D3:
                    game.DeploySoldier("Tisoy", 15, 1);
                    break;
                case Keys.D4:
                    game.DeploySoldier("jdj81341", 15, 1);
                    break;
                case Keys.D5:
                    game.DeploySoldier("rn_tonic", 15, 1);
                    break;
                case Keys.D6:
                    game.DeploySoldier("_jp0512", 15, 1);
                    break;
                case Keys.D7:
                    game.DeploySoldier("☣️Nägì Sêîshírø☣️:", 15, 1);
                    break;
                case Keys.D8:
                    game.DeploySoldier("Test8", 15, 1);
                    break;
                case Keys.D9:
                    game.DeploySoldier("Test9", 1000, 1);
                    break;
                case Keys.D0:
                    game.RemoveMissingSoldiers();
                    break;
                default:
                    break;
            }
        }
    }
}
