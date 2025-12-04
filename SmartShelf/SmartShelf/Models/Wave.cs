using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SmartShelf.Models
{
        //    <!-- Test
        //<Border x:Name = "Tank" BorderBrush="Gray" BorderThickness="3" CornerRadius="10"
        //        Width="150" Height="300" HorizontalAlignment="Center" VerticalAlignment="Center">
        //    <Grid ClipToBounds = "True" >

        //        // 水槽底色
        //        < Rectangle Fill="#E0E0E0"/>
        //        // 波浪（水面
        //        <Path x:Name="WavePath" Fill="#4DBBE5" Opacity="0.8"/>

        //    </Grid>
        //</Border>
        //-->
    internal class Wave
    {
        //private const double tankHeight = 330;   // 水槽高度
        //private const double waveWidth = 150;    // 波浪水平寬度
        //private const double waveHeight = 10;    // 波浪振幅（越大越明顯）

        //private double waveSpeed = 1.5;          // 波浪速度（可調整）秒數越小越快

        //private double tankWidth;
        //public Wave()
        //{
        //    tankWidth = Tank.Width;
        //    DrawWave(30); // 初始水位為 30%
        //    //StartWaveAnimation();
        //}

        //// 設定水位 0~100（百分比）
        //public void SetWaterLevel(double percent)
        //{
        //    if (percent < 0) percent = 0;
        //    if (percent > 100) percent = 100;
        //    DrawWave(percent);
        //}

        //// 根據水位重新繪製波浪
        //private void DrawWave(double percent)
        //{
        //    double level = 1 - percent / 100.0; // 轉換成比例（0 = 底部, 1 = 頂部）
        //    double waterHeight = tankHeight * level;

        //    PathGeometry geometry = new PathGeometry();
        //    PathFigure figure = new PathFigure();
        //    figure.StartPoint = new Point(0, waterHeight);

        //    // 產生 sinusoidal 波形
        //    for (double x = 0; x <= waveWidth; x += 8)
        //    {
        //        double y = waterHeight + Math.Sin(x / 25) * waveHeight;
        //        figure.Segments.Add(new LineSegment(new Point(x, y), true));
        //    }

        //    // 封閉底部（矩形）
        //    figure.Segments.Add(new LineSegment(new Point(waveWidth, tankHeight), true));
        //    figure.Segments.Add(new LineSegment(new Point(0, tankHeight), true));
        //    figure.IsClosed = true;

        //    geometry.Figures.Add(figure);
        //    WavePath.Data = geometry;
        //}

        //// 左右平移動畫產生波動感
        //private void StartWaveAnimation()
        //{
        //    TranslateTransform tt = new TranslateTransform();
        //    WavePath.RenderTransform = tt;

        //    DoubleAnimation anim = new DoubleAnimation
        //    {
        //        From = 0,
        //        To = -tankWidth,
        //        Duration = TimeSpan.FromSeconds(waveSpeed),
        //        RepeatBehavior = RepeatBehavior.Forever
        //    };

        //    tt.BeginAnimation(TranslateTransform.XProperty, anim);
        //}
    }
}
