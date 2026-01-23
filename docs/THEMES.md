# PulseDeck Themes Dev Guide

Branding: LAZYFROG-KZ | kindware.dev

## Goals

PulseDeck themes are designed to preserve a WinAmp-era aesthetic with modern readability. Keep beveled edges, LED readouts, and high-contrast accents.

## Theme Structure

Each theme lives in src/PulseDeck.UI/Themes and defines:

- Color palette (Frame, Bevel, LED, Buttons)
- Brush resources
- Gradients for Title Bar and Metallic Frame
- Common styles in CommonStyles.xaml

## Required Keys

These keys are required by MainWindow.xaml:

- FrameDarkColor, FrameMidColor, FrameLightColor, FrameHighlightColor
- BevelLightColor, BevelDarkColor
- LedBackgroundColor, LedTextColor, LedTextDimColor, LedAccentColor, LedGlowColor
- ButtonFaceColor, ButtonHoverColor, ButtonPressedColor
- TitleBarStartColor, TitleBarMidColor, TitleBarEndColor, TitleTextColor
- PlaylistBgColor, PlaylistTextColor, PlaylistSelectedColor, PlaylistHoverColor
- SliderTrackColor, SliderFillColor, SliderThumbColor

## Recommended Extras

- SpectrumLowColor, SpectrumMidColor, SpectrumHighColor, SpectrumPeakColor
- Custom gradient stops for TitleBarGradient and MetallicFrameGradient

## Packaging

1. Copy WinAmpClassic.xaml
2. Rename to YourThemeName.xaml
3. Adjust colors to your palette
4. Add to ThemeService.cs theme list

## Contribution Rules

- Preserve the PulseDeck PRO branding and “WinAmp-classic” feel
- Avoid flat “vibecode” styles; keep bevels, LED glow, metallic frame
- Test in both light and dark environments

