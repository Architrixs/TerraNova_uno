using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;

namespace TerraNova.Presentation
{
    public class DropCapTextBlock : Control
    {
        private TextBlock? _dropCapLetter;
        private TextBlock? _restOfText;

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(DropCapTextBlock), new PropertyMetadata(string.Empty, OnTextChanged));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }
        
        public static readonly DependencyProperty DropCapStyleProperty =
            DependencyProperty.Register(nameof(DropCapStyle), typeof(Style), typeof(DropCapTextBlock), new PropertyMetadata(null));

        public Style DropCapStyle
        {
            get => (Style)GetValue(DropCapStyleProperty);
            set => SetValue(DropCapStyleProperty, value);
        }

        public static readonly DependencyProperty LineHeightProperty =
            DependencyProperty.Register(nameof(LineHeight), typeof(double), typeof(DropCapTextBlock), new PropertyMetadata(0.0));

        public double LineHeight
        {
            get => (double)GetValue(LineHeightProperty);
            set => SetValue(LineHeightProperty, value);
        }

        public DropCapTextBlock()
        {
            DefaultStyleKey = typeof(DropCapTextBlock);
        }

        protected override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _dropCapLetter = GetTemplateChild("DropCapLetter") as TextBlock;
            _restOfText = GetTemplateChild("RestOfText") as TextBlock;
            UpdateText();
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DropCapTextBlock dropCapTextBlock)
            {
                dropCapTextBlock.UpdateText();
            }
        }

        private void UpdateText()
        {
            if (_dropCapLetter == null || _restOfText == null) return;

            var text = Text;
            if (string.IsNullOrEmpty(text))
            {
                _dropCapLetter.Text = string.Empty;
                _restOfText.Text = string.Empty;
                return;
            }

            _dropCapLetter.Text = text.Substring(0, 1);
            _restOfText.Text = text.Substring(1);
        }
    }
}
