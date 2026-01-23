
import React, { useState, useEffect, useRef, useMemo } from 'react';

type SkinId = 'retro' | 'modern' | 'neon' | 'steel' | 'win95' | 'vaporwave' | 'cyberdeck' | 'aqua' | 'hifi' | 'stealth';
type VisualizerMode = 'spectrum' | 'oscilloscope';

interface SkinConfig {
  name: string;
  containerClass: string;
  titleBarClass: string;
  displayClass: string;
  buttonClass: string;
  seekBarClass: string;
  progressClass: string;
  vizColor: string;
  textColor: string;
  accentColor: string;
  borderRadius: string;
  thumbClass: string;
}

const SKIN_DEFINITIONS: Record<SkinId, SkinConfig> = {
  retro: {
    name: 'Pulse Classic',
    containerClass: 'bg-slate-800 border-slate-600 shadow-black/80',
    titleBarClass: 'bg-gradient-to-r from-blue-900 to-blue-700 border-b border-white/20',
    displayClass: 'bg-black beveled-inset',
    buttonClass: 'bg-slate-700 beveled active:bg-slate-600',
    seekBarClass: 'bg-slate-900 beveled-inset',
    progressClass: 'bg-cyan-500 shadow-[0_0_8px_rgba(6,182,212,0.6)]',
    vizColor: '#06b6d4',
    textColor: 'text-cyan-400',
    accentColor: 'text-slate-300',
    borderRadius: 'rounded-sm',
    thumbClass: 'w-3 h-5 bg-slate-400 beveled cursor-pointer shadow-md',
  },
  modern: {
    name: 'Pulse Modern',
    containerClass: 'bg-white border-slate-200 shadow-xl shadow-slate-200/50',
    titleBarClass: 'bg-slate-50 border-b border-slate-100',
    displayClass: 'bg-slate-50 border border-slate-200 rounded-lg',
    buttonClass: 'bg-white border border-slate-200 hover:bg-slate-50 active:bg-slate-100 rounded-full shadow-sm',
    seekBarClass: 'bg-slate-100 rounded-full',
    progressClass: 'bg-slate-900 rounded-full',
    vizColor: '#0f172a',
    textColor: 'text-slate-900',
    accentColor: 'text-slate-500',
    borderRadius: 'rounded-2xl',
    thumbClass: 'w-4 h-4 bg-slate-900 rounded-full cursor-pointer shadow-lg border-2 border-white',
  },
  neon: {
    name: 'Neon Night',
    containerClass: 'bg-black border-purple-500/50 shadow-purple-500/20',
    titleBarClass: 'bg-zinc-900 border-b border-purple-500/30',
    displayClass: 'bg-zinc-900 border border-purple-900/50 rounded-md',
    buttonClass: 'bg-zinc-900 border border-purple-500/20 hover:border-purple-500/50 text-purple-400',
    seekBarClass: 'bg-zinc-950 border border-purple-900 rounded-full',
    progressClass: 'bg-purple-500 shadow-[0_0_15px_rgba(168,85,247,0.8)] rounded-full',
    vizColor: '#a855f7',
    textColor: 'text-purple-400 led-glow',
    accentColor: 'text-purple-300',
    borderRadius: 'rounded-lg',
    thumbClass: 'w-4 h-4 bg-purple-400 rounded-full cursor-pointer shadow-[0_0_10px_#a855f7]',
  },
  steel: {
    name: 'Brushed Steel',
    containerClass: 'bg-[#b8b8b8] border-[#808080] shadow-black/40',
    titleBarClass: 'bg-gradient-to-b from-[#e0e0e0] to-[#a0a0a0] border-b border-white/50',
    displayClass: 'bg-[#203020] border-2 border-[#405040] rounded-sm',
    buttonClass: 'bg-[#d0d0d0] beveled hover:bg-[#d8d8d8] active:bg-[#c0c0c0] text-black',
    seekBarClass: 'bg-[#606060] beveled-inset rounded-sm',
    progressClass: 'bg-[#00ff00] shadow-[0_0_10px_rgba(0,255,0,0.5)]',
    vizColor: '#00ff00',
    textColor: 'text-[#00ff00] retro-font',
    accentColor: 'text-black',
    borderRadius: 'rounded-none',
    thumbClass: 'w-2 h-6 bg-[#808080] border border-black cursor-pointer shadow-sm',
  },
  win95: {
    name: 'Windows 95',
    containerClass: 'bg-[#c0c0c0] border-[#ffffff] border-t-2 border-l-2 border-r-[#808080] border-b-[#808080] shadow-none',
    titleBarClass: 'bg-[#000080] border-b border-white/20',
    displayClass: 'bg-white border-t-2 border-l-2 border-[#808080] border-r-[#ffffff] border-b-[#ffffff]',
    buttonClass: 'bg-[#c0c0c0] border-t-2 border-l-2 border-[#ffffff] border-r-[#808080] border-b-[#808080] active:border-t-[#808080] active:border-l-[#808080] active:border-r-[#ffffff] active:border-b-[#ffffff]',
    seekBarClass: 'bg-[#c0c0c0] border-t-2 border-l-2 border-[#808080] border-r-[#ffffff] border-b-[#ffffff]',
    progressClass: 'bg-[#000080]',
    vizColor: '#000080',
    textColor: 'text-black font-sans font-bold',
    accentColor: 'text-white',
    borderRadius: 'rounded-none',
    thumbClass: 'w-4 h-6 bg-[#c0c0c0] border-t-2 border-l-2 border-[#ffffff] border-r-[#808080] border-b-[#808080]',
  },
  vaporwave: {
    name: 'Vapor Wave',
    containerClass: 'bg-gradient-to-br from-[#ff71ce] to-[#01cdfe] border-white/50 shadow-[0_0_20px_rgba(255,113,206,0.4)]',
    titleBarClass: 'bg-white/20 backdrop-blur-sm border-b border-white/30',
    displayClass: 'bg-[#05001e]/80 border border-[#b967ff] rounded-none shadow-[inset_0_0_10px_rgba(185,103,255,0.5)]',
    buttonClass: 'bg-[#fffb96] border border-[#ff71ce] hover:bg-white active:bg-[#01cdfe] text-[#05001e] font-bold',
    seekBarClass: 'bg-[#05001e] border border-[#01cdfe]',
    progressClass: 'bg-gradient-to-r from-[#ff71ce] to-[#b967ff]',
    vizColor: '#ff71ce',
    textColor: 'text-[#01cdfe] italic retro-font',
    accentColor: 'text-white',
    borderRadius: 'rounded-none',
    thumbClass: 'w-4 h-4 bg-white rounded-none shadow-[0_0_8px_white]',
  },
  cyberdeck: {
    name: 'Cyber Deck',
    containerClass: 'bg-[#050505] border-[#00ff41]/40 shadow-[0_0_15px_rgba(0,255,65,0.2)]',
    titleBarClass: 'bg-[#00ff41]/10 border-b border-[#00ff41]/30',
    displayClass: 'bg-[#001500] border border-[#00ff41]/50 rounded-none shadow-[inset_0_0_15px_#003b00]',
    buttonClass: 'bg-black border border-[#00ff41]/20 hover:border-[#00ff41]/60 text-[#00ff41] hover:bg-[#00ff41]/10',
    seekBarClass: 'bg-[#001500] border border-[#00ff41]/20',
    progressClass: 'bg-[#00ff41] shadow-[0_0_10px_#00ff41]',
    vizColor: '#00ff41',
    textColor: 'text-[#00ff41] font-mono led-glow',
    accentColor: 'text-[#00ff41]/80',
    borderRadius: 'rounded-none',
    thumbClass: 'w-2 h-6 bg-[#00ff41] shadow-[0_0_10px_#00ff41] cursor-pointer',
  },
  aqua: {
    name: 'Aqua Gloss',
    containerClass: 'bg-gradient-to-b from-[#f0f5f9] to-[#d9e4ec] border-white shadow-2xl',
    titleBarClass: 'bg-gradient-to-b from-[#66a6ff] to-[#89f7fe] rounded-t-xl border-b border-white/40',
    displayClass: 'bg-white/80 border border-white rounded-xl shadow-inner backdrop-blur-md',
    buttonClass: 'bg-gradient-to-b from-[#89f7fe] to-[#66a6ff] rounded-full border border-white shadow-md hover:brightness-110 active:shadow-inner text-white',
    seekBarClass: 'bg-slate-200/50 rounded-full shadow-inner overflow-hidden',
    progressClass: 'bg-gradient-to-r from-[#4facfe] to-[#00f2fe] rounded-full',
    vizColor: '#4facfe',
    textColor: 'text-slate-800 font-sans',
    accentColor: 'text-slate-600',
    borderRadius: 'rounded-2xl',
    thumbClass: 'w-5 h-5 bg-white rounded-full shadow-lg border border-slate-200 cursor-pointer',
  },
  hifi: {
    name: 'Vintage Hi-Fi',
    containerClass: 'bg-[#2d1b0d] border-[#5e3a1e] shadow-2xl',
    titleBarClass: 'bg-gradient-to-r from-[#5e3a1e] to-[#8b5a2b] border-b border-[#d4af37]/30',
    displayClass: 'bg-[#1a0f08] border border-[#d4af37]/40 rounded-sm shadow-[inset_0_0_20px_rgba(212,175,55,0.1)]',
    buttonClass: 'bg-[#d4af37] border-2 border-[#b8860b] hover:brightness-110 active:brightness-90 text-[#2d1b0d] font-bold shadow-md',
    seekBarClass: 'bg-[#3e2716] border border-[#d4af37]/20 rounded-none',
    progressClass: 'bg-[#d4af37] shadow-[0_0_15px_rgba(212,175,55,0.4)]',
    vizColor: '#d4af37',
    textColor: 'text-[#ffcc33] retro-font',
    accentColor: 'text-[#d4af37]',
    borderRadius: 'rounded-sm',
    thumbClass: 'w-6 h-6 bg-[#d4af37] border-2 border-[#b8860b] shadow-xl',
  },
  stealth: {
    name: 'Stealth Deck',
    containerClass: 'bg-[#121212] border-[#333333] shadow-black',
    titleBarClass: 'bg-[#1a1a1a] border-b border-[#ff4500]/20',
    displayClass: 'bg-[#0a0a0a] border border-[#333333] rounded-none',
    buttonClass: 'bg-[#1a1a1a] border border-[#333333] hover:border-[#ff4500]/50 text-[#ff4500] hover:bg-[#ff4500]/5',
    seekBarClass: 'bg-[#0a0a0a] border border-[#333333]',
    progressClass: 'bg-[#ff4500] shadow-[0_0_10px_rgba(255,69,0,0.6)]',
    vizColor: '#ff4500',
    textColor: 'text-[#ff4500] font-mono tracking-tighter led-glow',
    accentColor: 'text-[#ff4500]/70',
    borderRadius: 'rounded-none',
    thumbClass: 'w-4 h-4 bg-[#ff4500] shadow-[0_0_8px_#ff4500] rounded-none',
  }
};

const DURATION = 214; 
const TRACK_TITLE = "PulseDeck - engineering_blueprint.flac";

const RetroPlayerMockup: React.FC = () => {
  const [isPlaying, setIsPlaying] = useState(false);
  const [time, setTime] = useState(0);
  const [volume, setVolume] = useState(75);
  const [skinId, setSkinId] = useState<SkinId>('retro');
  const [vizMode, setVizMode] = useState<VisualizerMode>('spectrum');
  const [isHoveringDisplay, setIsHoveringDisplay] = useState(false);
  const [isSkinLoading, setIsSkinLoading] = useState(false);
  const [isSeeking, setIsSeeking] = useState(false);
  const [vuLevel, setVuLevel] = useState(0);
  
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const titleContainerRef = useRef<HTMLDivElement>(null);
  const titleTextRef = useRef<HTMLSpanElement>(null);
  const [shouldMarquee, setShouldMarquee] = useState(false);

  const activeSkin = useMemo(() => SKIN_DEFINITIONS[skinId], [skinId]);

  // Visualizer cycle function
  const cycleVizMode = () => {
    setVizMode(prev => prev === 'spectrum' ? 'oscilloscope' : 'spectrum');
  };

  // VU Meter Logic
  useEffect(() => {
    let vuInterval: any;
    if (isPlaying) {
      vuInterval = setInterval(() => {
        // VU level based on volume + some random jitter for "signal" effect
        const base = (volume / 100) * 8;
        const jitter = Math.random() * 4;
        setVuLevel(Math.min(12, Math.max(1, Math.round(base + jitter))));
      }, 100);
    } else {
      setVuLevel(0);
    }
    return () => clearInterval(vuInterval);
  }, [isPlaying, volume]);

  // Skin switching logic with simulated loading
  const handleSkinChange = (newSkinId: SkinId) => {
    if (newSkinId === skinId) return;
    setIsSkinLoading(true);
    // Simulate legacy OS delay
    setTimeout(() => {
      setSkinId(newSkinId);
      setIsSkinLoading(false);
    }, 400);
  };

  useEffect(() => {
    let interval: any;
    if (isPlaying && !isSeeking) {
      interval = setInterval(() => {
        setTime(t => (t >= DURATION ? 0 : t + 1));
      }, 1000);
    }
    return () => clearInterval(interval);
  }, [isPlaying, isSeeking]);

  // Handle Marquee Width Logic
  useEffect(() => {
    if (titleContainerRef.current && titleTextRef.current) {
      setShouldMarquee(titleTextRef.current.offsetWidth > titleContainerRef.current.offsetWidth);
    }
  }, [skinId, activeSkin]);

  // Visualizer Animation
  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    let animationFrame: number;
    const render = () => {
      ctx.clearRect(0, 0, canvas.width, canvas.height);
      const color = activeSkin.vizColor;

      if (vizMode === 'spectrum') {
        const barWidth = 4;
        const gap = 2;
        const barCount = Math.floor(canvas.width / (barWidth + gap));
        
        for (let i = 0; i < barCount; i++) {
          const height = isPlaying 
            ? ((Math.random() * (canvas.height * 0.8)) + (canvas.height * 0.1)) * (volume / 100)
            : Math.sin(i * 0.5 + Date.now() * 0.002) * 5 + 10;
          ctx.fillStyle = color;
          ctx.fillRect(i * (barWidth + gap), canvas.height - height, barWidth, height);
        }
      } else {
        ctx.beginPath();
        ctx.strokeStyle = color;
        ctx.lineWidth = 2;
        ctx.moveTo(0, canvas.height / 2);
        
        const points = 40;
        const step = canvas.width / points;
        
        for (let i = 0; i <= points; i++) {
          const x = i * step;
          const noise = isPlaying ? (Math.random() - 0.5) * 10 * (volume / 100) : 0;
          const wave = Math.sin(i * 0.4 + Date.now() * 0.01) * (isPlaying ? 15 : 5) * (volume / 100);
          const y = (canvas.height / 2) + wave + noise;
          ctx.lineTo(x, y);
        }
        ctx.stroke();
      }
      
      animationFrame = requestAnimationFrame(render);
    };

    render();
    return () => cancelAnimationFrame(animationFrame);
  }, [isPlaying, vizMode, activeSkin, volume]);

  const formatTime = (s: number) => {
    const mins = Math.floor(s / 60);
    const secs = s % 60;
    return `${mins.toString().padStart(2, '0')}:${secs.toString().padStart(2, '0')}`;
  };

  const handleVolumeChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setVolume(parseInt(e.target.value));
  };

  const handleSeekChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setTime(parseInt(e.target.value));
  };

  const progressPercentage = (time / DURATION) * 100;

  return (
    <div className={`relative p-4 border-2 transition-all duration-500 shadow-2xl inline-block max-w-md w-full ${activeSkin.containerClass} ${activeSkin.borderRadius}`}>
      {/* Simulated Skin Loading Overlay */}
      {isSkinLoading && (
        <div className="absolute inset-0 z-[100] flex items-center justify-center bg-black/60 backdrop-blur-[2px] transition-opacity">
          <div className="flex flex-col items-center">
             <div className="w-12 h-12 border-4 border-cyan-500 border-t-transparent rounded-full animate-spin mb-2"></div>
             <span className="text-[10px] font-bold text-cyan-400 retro-font animate-pulse">LOADING SKIN...</span>
          </div>
        </div>
      )}

      {/* Dynamic Keyframes for Marquee */}
      <style>{`
        @keyframes marquee {
          0% { transform: translateX(0); }
          100% { transform: translateX(-50%); }
        }
        .marquee-animation {
          display: inline-block;
          white-space: nowrap;
          animation: marquee 8s linear infinite;
        }
        .marquee-paused {
          animation-play-state: paused;
        }
      `}</style>

      {/* Title Bar */}
      <div className={`p-1 px-3 flex justify-between items-center mb-2 transition-all duration-500 ${activeSkin.titleBarClass}`}>
        <span className={`text-[10px] font-bold tracking-widest uppercase retro-font ${activeSkin.accentColor}`}>
          {activeSkin.name}
        </span>
        <div className="flex gap-1.5">
          <div className="w-2.5 h-2.5 rounded-full bg-red-500/40"></div>
          <div className="w-2.5 h-2.5 rounded-full bg-yellow-500/40"></div>
          <div className="w-2.5 h-2.5 rounded-full bg-green-500/40"></div>
        </div>
      </div>

      {/* Main Deck Display */}
      <div 
        className={`p-4 mb-3 flex items-center gap-6 transition-all duration-500 overflow-hidden ${activeSkin.displayClass}`}
        onMouseEnter={() => setIsHoveringDisplay(true)}
        onMouseLeave={() => setIsHoveringDisplay(false)}
      >
        <div className="flex-1 overflow-hidden">
          <div 
            ref={titleContainerRef}
            className="overflow-hidden relative h-4 w-full"
          >
            <div className={`text-[9px] uppercase mb-1 font-bold whitespace-nowrap ${activeSkin.textColor} ${shouldMarquee ? 'marquee-animation' : ''} ${(!isPlaying || isHoveringDisplay) ? 'marquee-paused' : ''}`}>
              <span ref={titleTextRef} className="pr-8">Currently Playing: {TRACK_TITLE}</span>
              {shouldMarquee && <span className="pr-8">Currently Playing: {TRACK_TITLE}</span>}
            </div>
          </div>
          <div className={`text-4xl retro-font tabular-nums transition-colors duration-500 ${activeSkin.textColor}`}>
            {formatTime(time)}
          </div>
        </div>
        
        {/* Visualizer Container with Cycle Toggle */}
        <div className="h-16 w-32 bg-black/20 border border-white/5 rounded-sm flex flex-col items-stretch overflow-hidden group relative">
          <canvas 
            ref={canvasRef} 
            width={128} 
            height={64} 
            className="w-full h-full cursor-pointer"
            onClick={cycleVizMode}
            title="Click to cycle mode"
          />
          {/* Mode Overlay Button */}
          <button 
            onClick={cycleVizMode}
            className="absolute bottom-0 left-0 w-full bg-black/60 text-[7px] py-0.5 font-bold uppercase text-cyan-400 opacity-0 group-hover:opacity-100 transition-opacity border-t border-cyan-500/30"
          >
            Mode: {vizMode}
          </button>
        </div>
      </div>

      {/* Interactive Seek Bar */}
      <div className={`h-6 w-full mb-4 relative flex items-center group transition-all duration-500`}>
        {/* Actual Progress Bar Visuals */}
        <div className={`absolute inset-x-0 h-2.5 transition-all duration-500 overflow-hidden ${activeSkin.seekBarClass}`}>
          <div 
            className={`h-full ${activeSkin.progressClass} transition-all duration-500`}
            style={{ 
              width: `${progressPercentage}%`,
              transition: isPlaying && !isSeeking ? 'width 1000ms linear' : 'none'
            }}
          ></div>
        </div>
        
        {/* Draggable Scrubber Overlay */}
        <div 
          className={`absolute pointer-events-none transition-all duration-300 transform -translate-x-1/2 ${activeSkin.thumbClass} opacity-0 group-hover:opacity-100`}
          style={{ 
            left: `${progressPercentage}%`,
            transition: isPlaying && !isSeeking ? 'left 1000ms linear, opacity 0.3s' : 'opacity 0.3s'
          }}
        ></div>

        {/* Input Range Overlay for Interaction */}
        <input 
          type="range"
          min="0"
          max={DURATION}
          value={time}
          onMouseDown={() => setIsSeeking(true)}
          onMouseUp={() => setIsSeeking(false)}
          onChange={handleSeekChange}
          className="absolute inset-x-0 w-full h-full opacity-0 cursor-pointer z-10"
        />
      </div>

      {/* Volume System (Slider + VU Meter) */}
      <div className="flex flex-col gap-1.5 mb-5 px-1">
        <div className="flex justify-between items-center mb-1">
          <span className={`text-[8px] font-bold uppercase tracking-widest ${activeSkin.accentColor}`}>Volume Deck</span>
          <span className={`text-[9px] font-bold mono ${activeSkin.textColor}`}>{volume}%</span>
        </div>
        
        <div className="flex items-center gap-4 h-8">
           {/* Multi-segment LED VU Meter */}
           <div className={`flex gap-0.5 h-full items-end p-1.5 beveled-inset bg-black/40 rounded-sm`}>
              {[...Array(12)].map((_, i) => (
                <div 
                  key={i} 
                  className={`w-1.5 transition-all duration-75 ${
                    i < vuLevel 
                      ? (i > 9 ? 'bg-red-500 shadow-[0_0_5px_#ef4444]' : i > 7 ? 'bg-yellow-400 shadow-[0_0_5px_#fbbf24]' : 'bg-green-500 shadow-[0_0_5px_#22c55e]') 
                      : 'bg-slate-900'
                  }`}
                  style={{ height: `${(i + 1) * 8}%` }}
                ></div>
              ))}
           </div>

           {/* Professional Fader-style Slider */}
           <div className="flex-1 relative h-6 flex items-center group">
              {/* Tick Marks */}
              <div className="absolute inset-x-0 flex justify-between px-1 opacity-40">
                {[...Array(11)].map((_, i) => (
                  <div key={i} className={`w-[1px] h-2 ${activeSkin.accentColor.replace('text-', 'bg-')}`}></div>
                ))}
              </div>
              
              {/* Slider Track */}
              <div className={`absolute inset-x-0 h-1 transition-all duration-500 ${activeSkin.seekBarClass} pointer-events-none`}>
                <div 
                  className={`h-full transition-all duration-500 ${activeSkin.progressClass}`}
                  style={{ width: `${volume}%` }}
                ></div>
              </div>

              {/* Slider Thumb */}
              <div 
                className={`absolute pointer-events-none transition-all duration-300 ${activeSkin.thumbClass} transform -translate-x-1/2 shadow-lg group-hover:scale-110`}
                style={{ left: `${volume}%` }}
              ></div>

              {/* Input Overlay */}
              <input 
                type="range" 
                min="0" 
                max="100" 
                value={volume} 
                onChange={handleVolumeChange}
                className="absolute w-full h-full opacity-0 cursor-pointer z-10"
              />
           </div>
        </div>
      </div>

      {/* Controls */}
      <div className="grid grid-cols-5 gap-2.5">
        {['prev', 'play', 'stop', 'next', 'eject'].map((action) => (
          <button 
            key={action}
            onClick={() => {
              if (action === 'play') setIsPlaying(!isPlaying);
              if (action === 'stop') { setIsPlaying(false); setTime(0); }
            }}
            className={`p-3 flex justify-center items-center transition-all duration-500 ${activeSkin.buttonClass}`}
            title={action.toUpperCase()}
          >
            {action === 'play' ? (
              isPlaying ? (
                <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M6 19h4V5H6v14zm8-14v14h4V5h-4z"/></svg>
              ) : (
                <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M8 5v14l11-7z"/></svg>
              )
            ) : action === 'prev' ? (
              <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M6 6h2v12H6zm3.5 6L19 6v12z"/></svg>
            ) : action === 'stop' ? (
              <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M6 6h12v12H6z"/></svg>
            ) : action === 'next' ? (
              <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M5 12l10 6V6zM19 6h-2v12h2z"/></svg>
            ) : (
              <svg className="w-5 h-5" fill="currentColor" viewBox="0 0 24 24"><path d="M12 5L7 10h10l-5-5zM5 14h14v2H5v-2z"/></svg>
            )}
          </button>
        ))}
      </div>

      {/* Engine Toggles */}
      <div className="mt-6 space-y-4 pt-4 border-t border-white/10">
        <div className="flex flex-col gap-2">
          <span className="text-[10px] font-bold text-slate-500 uppercase tracking-widest px-1">Skin Engine</span>
          <div className="grid grid-cols-4 gap-1.5">
            {(Object.keys(SKIN_DEFINITIONS) as SkinId[]).map(s => (
              <button 
                key={s}
                onClick={() => handleSkinChange(s)}
                className={`text-[9px] py-2 rounded-sm transition-all uppercase font-bold border ${
                  skinId === s ? 'bg-cyan-600 border-cyan-400 text-white shadow-[0_0_10px_rgba(6,182,212,0.4)]' : 'bg-slate-800 border-slate-700 text-slate-400 hover:text-slate-200'
                }`}
              >
                {s.substring(0, 4)}
              </button>
            ))}
          </div>
        </div>
        
        <div className="flex flex-col gap-2">
          <span className="text-[10px] font-bold text-slate-500 uppercase tracking-widest px-1">Visualizer Toggle</span>
          <div className="grid grid-cols-1 gap-1.5">
            <button 
              onClick={cycleVizMode}
              className={`text-[9px] py-2 rounded-sm transition-all uppercase font-bold border flex items-center justify-center gap-3 bg-slate-800 border-slate-700 text-slate-200 hover:bg-slate-700`}
            >
              <div className="flex gap-1">
                <div className={`w-2 h-2 rounded-full ${vizMode === 'spectrum' ? 'bg-cyan-500 shadow-[0_0_5px_#06b6d4]' : 'bg-slate-900'}`}></div>
                <div className={`w-2 h-2 rounded-full ${vizMode === 'oscilloscope' ? 'bg-cyan-500 shadow-[0_0_5px_#06b6d4]' : 'bg-slate-900'}`}></div>
              </div>
              <span>MODE: {vizMode}</span>
            </button>
          </div>
        </div>
      </div>

      {/* Footer Details */}
      <div className="flex justify-between mt-6 px-1">
        <div className="flex gap-3 text-slate-400">
          <span className={`text-[10px] font-black uppercase tracking-tighter transition-colors duration-500 ${activeSkin.accentColor}`}>EQ: ON</span>
          <span className={`text-[10px] font-black uppercase tracking-tighter transition-colors duration-500 ${activeSkin.accentColor}`}>SHUFFLE: OFF</span>
        </div>
        <div className={`text-[10px] font-black tracking-tighter uppercase transition-colors duration-500 ${activeSkin.accentColor}`}>
          1411 KBPS / 44.1 KHZ
        </div>
      </div>
    </div>
  );
};

export default RetroPlayerMockup;
