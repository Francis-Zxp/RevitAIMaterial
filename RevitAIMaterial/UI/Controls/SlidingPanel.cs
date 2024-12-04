using System.Windows;
using System.Windows.Controls;

namespace RevitAIMaterial.UI.Controls
{
    public class SlidingPanel : ContentControl
    {
        public static readonly DependencyProperty PositionProperty = 
            DependencyProperty.Register("Position", typeof(PanelPosition), typeof(SlidingPanel), new PropertyMetadata(PanelPosition.Left));

        public PanelPosition Position
        {
            get => (PanelPosition)GetValue(PositionProperty);
            set => SetValue(PositionProperty, value);
        }

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register("IsExpanded", typeof(bool), typeof(SlidingPanel), new PropertyMetadata(false));

        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        static SlidingPanel()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SlidingPanel), new FrameworkPropertyMetadata(typeof(SlidingPanel)));
        }
    }

    public enum PanelPosition
    {
        Left,
        Right
    }
} 