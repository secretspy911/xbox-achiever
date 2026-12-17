using System.Threading;

namespace XboxAchiever.Core.Games
{
    internal class FFResonance : XboxGame
    {
        public FFResonance(CancellationToken cancellationToken) : base(cancellationToken) { }

        public override void Start()
        {
            // Start focused on Skill, with the Syphon skill in the menu memory. Must be in fast mode. Menu must be in remember mode.
            // Only one enemy must be alive.
            while (!cancellationToken.IsCancellationRequested)
            {
                UseSkill();                
                Thread.Sleep(2000); // Wait for the stagger animation
                UseSkill();

                // Cast resonance
                Thread.Sleep(1000); // Wait for the resonance menu
                MoveInMenu(Direction.Up);
                PressButton(XboxController.Button.A);
                PressButton(XboxController.Button.A);
                Thread.Sleep(1000); // Wait for the resonance animation
                PressButton(XboxController.Button.Select); // Cut resonance animation
                Thread.Sleep(2000); // Wait for the resonance animation
            }
        }

        // Skill must be selected in menu memory
        private void UseSkill()
        {
            // Open the skill menu
            PressButton(XboxController.Button.A);

            // Select the skill
            PressButton(XboxController.Button.A);

            // Use the skill
            PressButton(XboxController.Button.A);

            Thread.Sleep(1000); // Wait for the skill animation
        }

        private void MoveInMenu(Direction direction)
        {
            xboxController.Move(direction, 100);
            Thread.Sleep(250);
        }

        private void PressButton(XboxController.Button button)
        {
            xboxController.PressButton(button);
            Thread.Sleep(250);
        }
    }
}
