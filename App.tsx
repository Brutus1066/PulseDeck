
import React, { useState } from 'react';
import { SectionId, BlueprintSection } from './types';
import { BLUEPRINT_CONTENT } from './constants/blueprintData';
import RetroPlayerMockup from './components/RetroPlayerMockup';
import CodeSnippet from './components/CodeSnippet';

const SECTIONS: BlueprintSection[] = [
  { id: SectionId.EXECUTIVE, title: "Executive Summary", icon: "📋" },
  { id: SectionId.DESIGN, title: "UI/UX Design Spec", icon: "🎨" },
  { id: SectionId.ARCHITECTURE, title: "System Architecture", icon: "🏗️" },
  { id: SectionId.MODELS, title: "Data Models", icon: "💾" },
  { id: SectionId.CODE, title: "Pseudocode & Scaffolding", icon: "💻" },
  { id: SectionId.BUILD, title: "Build & Release Plan", icon: "🚀" },
];

const App: React.FC = () => {
  const [activeSection, setActiveSection] = useState<SectionId>(SectionId.EXECUTIVE);

  const renderContent = () => {
    switch (activeSection) {
      case SectionId.EXECUTIVE:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
            <div>
              <div className="flex flex-col md:flex-row md:items-baseline gap-2 mb-4">
                <h2 className="text-4xl font-bold bg-gradient-to-r from-white to-slate-500 bg-clip-text text-transparent">
                  Project: {BLUEPRINT_CONTENT.executive.name}
                </h2>
                <span className="text-slate-500 mono text-sm font-bold">v{BLUEPRINT_CONTENT.executive.version}</span>
              </div>
              <p className="text-xl text-cyan-400 font-semibold mb-6">{BLUEPRINT_CONTENT.executive.tagline}</p>
              <div className="p-6 bg-slate-900/50 border border-slate-800 rounded-xl leading-relaxed">
                {BLUEPRINT_CONTENT.executive.summary}
              </div>
            </div>

            <div className="grid md:grid-cols-2 gap-6">
              <div className="p-6 bg-slate-900/50 border border-slate-800 rounded-xl">
                <h3 className="text-lg font-bold text-white mb-4">Technical Stack Selection</h3>
                <ul className="space-y-3">
                  <li className="flex items-start gap-2">
                    <span className="text-cyan-500 mt-1">✓</span>
                    <div>
                      <span className="font-bold text-slate-200">WPF (.NET 8/9):</span>
                      <p className="text-sm text-slate-400">Native Windows UI with DirectX acceleration.</p>
                    </div>
                  </li>
                  <li className="flex items-start gap-2">
                    <span className="text-cyan-500 mt-1">✓</span>
                    <div>
                      <span className="font-bold text-slate-200">NAudio Library:</span>
                      <p className="text-sm text-slate-400">Low-level audio device control and signal processing.</p>
                    </div>
                  </li>
                  <li className="flex items-start gap-2">
                    <span className="text-cyan-500 mt-1">✓</span>
                    <div>
                      <span className="font-bold text-slate-200">SQLite Index:</span>
                      <p className="text-sm text-slate-400">High-performance local metadata storage.</p>
                    </div>
                  </li>
                </ul>
              </div>
              <div className="p-6 bg-slate-900/50 border border-slate-800 rounded-xl flex flex-col justify-between">
                <div>
                  <h3 className="text-lg font-bold text-white mb-4">Product Philosophy</h3>
                  <p className="text-slate-400 text-sm italic">
                    "No generic flat design. We build tools that feel like heavy metal rack-mounted hardware. Click sounds, glowing tubes, and beveled buttons are not features; they are the soul of PulseDeck."
                  </p>
                </div>
                <div className="mt-6 pt-4 border-t border-slate-800">
                  <p className="text-xs text-slate-500 mb-1">DESIGNED BY</p>
                  <p className="text-cyan-400 font-bold tracking-widest uppercase">{BLUEPRINT_CONTENT.executive.creator}</p>
                </div>
              </div>
            </div>
          </div>
        );

      case SectionId.DESIGN:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
            <div className="flex flex-col lg:flex-row gap-12 items-center lg:items-start">
              <div className="flex-1 space-y-6">
                <h2 className="text-3xl font-bold">Visual Identity</h2>
                <div className="grid grid-cols-2 gap-4">
                  <div className="p-4 bg-slate-900 border border-slate-800 rounded">
                    <div className="h-8 w-full bg-cyan-500 rounded mb-2"></div>
                    <span className="text-xs mono">#06b6d4 (Neon Cyan)</span>
                  </div>
                  <div className="p-4 bg-slate-900 border border-slate-800 rounded">
                    <div className="h-8 w-full bg-slate-800 rounded mb-2"></div>
                    <span className="text-xs mono">#1e293b (Industrial Gray)</span>
                  </div>
                </div>
                <div className="prose prose-invert max-w-none text-slate-400">
                  <p><strong>Design Principles:</strong></p>
                  <ul>
                    <li><strong>Bevels Everywhere:</strong> Every button must have a 2px highlight (Top/Left) and 2px shadow (Bottom/Right).</li>
                    <li><strong>LED Typography:</strong> Use segmented fonts for time and bitrate displays.</li>
                    <li><strong>Dockable Windows:</strong> The main deck, playlist, and EQ are separate window instances that snap to each other's edges.</li>
                  </ul>
                </div>
              </div>
              <div className="w-full max-w-md">
                <h3 className="text-xs font-bold text-slate-500 mb-4 uppercase tracking-widest text-center">Live Preview Mockup</h3>
                <RetroPlayerMockup />
              </div>
            </div>
          </div>
        );

      case SectionId.ARCHITECTURE:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
             <h2 className="text-3xl font-bold">Architecture Overview</h2>
             <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
               {BLUEPRINT_CONTENT.architecture.modules.map((mod, i) => (
                 <div key={i} className="p-5 bg-slate-900 border border-slate-800 rounded-lg hover:border-cyan-500/50 transition-colors">
                    <h4 className="font-bold text-cyan-400 mb-2">{mod.name}</h4>
                    <p className="text-sm text-slate-400 leading-relaxed">{mod.desc}</p>
                 </div>
               ))}
             </div>
             <div>
               <h3 className="text-xl font-bold mb-4">Repository Structure</h3>
               <CodeSnippet language="txt" code={BLUEPRINT_CONTENT.architecture.folderStructure} />
             </div>
          </div>
        );

      case SectionId.MODELS:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
             <h2 className="text-3xl font-bold">Data Models</h2>
             <div className="space-y-4">
               {Object.entries(BLUEPRINT_CONTENT.models).map(([name, schema]) => (
                 <div key={name} className="flex flex-col md:flex-row gap-4 p-4 bg-slate-900/50 border border-slate-800 rounded-lg">
                    <span className="w-32 font-bold text-cyan-500 uppercase text-sm tracking-tighter">{name}</span>
                    <span className="mono text-slate-300 text-sm flex-1">{schema}</span>
                 </div>
               ))}
             </div>
          </div>
        );

      case SectionId.CODE:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
             <h2 className="text-3xl font-bold">Pseudocode & Scaffolding</h2>
             
             <div>
               <h3 className="text-xl font-bold text-slate-200">AudioEngine Workflow</h3>
               <p className="text-slate-400 mb-2 text-sm">Typical play cycle using NAudio `IWavePlayer` and `AudioFileReader`.</p>
               <CodeSnippet code={`
public class AudioEngine : IAudioEngine {
    private IWavePlayer _outputDevice;
    private AudioFileReader _audioFile;

    public void Play(string path) {
        Stop();
        _audioFile = new AudioFileReader(path);
        _outputDevice = new WaveOutEvent { DesiredLatency = 100 };
        _outputDevice.Init(_audioFile);
        _outputDevice.Play();
        
        // Broadcast Event
        EventBus.Publish(new PlaybackStartedEvent(_audioFile.TotalTime));
    }

    public void SetVolume(float volume) {
        if (_audioFile != null) _audioFile.Volume = volume;
    }
}
`} />
             </div>

             <div>
               <h3 className="text-xl font-bold text-slate-200">Skin JSON Schema</h3>
               <p className="text-slate-400 mb-2 text-sm">Example definition for a custom theme.</p>
               <CodeSnippet language="json" code={`
{
  "name": "Cyanide Neon",
  "version": "1.0",
  "author": "${BLUEPRINT_CONTENT.executive.creator}",
  "bitmaps": {
    "main_deck": "main.png",
    "buttons": "buttons.png"
  },
  "regions": {
    "btn_play": { "x": 0, "y": 0, "w": 40, "h": 40 },
    "btn_stop": { "x": 40, "y": 0, "w": 40, "h": 40 },
    "led_display": { "x": 100, "y": 50, "color": "#00FFFF" }
  },
  "fonts": {
    "main": "Orbitron-Regular.ttf",
    "led": "Digital-7.ttf"
  }
}
`} />
             </div>
          </div>
        );

      case SectionId.BUILD:
        return (
          <div className="space-y-8 animate-in fade-in duration-500">
             <h2 className="text-3xl font-bold">Build & Release Roadmap</h2>
             <div className="space-y-6">
                {BLUEPRINT_CONTENT.milestones.map((m) => (
                  <div key={m.id} className="relative pl-12 border-l-2 border-slate-800 pb-8 last:pb-0">
                    <div className="absolute left-[-11px] top-0 w-5 h-5 bg-cyan-600 rounded-full border-4 border-slate-950"></div>
                    <div className="flex justify-between items-center mb-1">
                      <h4 className="font-bold text-lg text-white">{m.name}</h4>
                      <span className="text-xs mono text-cyan-500 font-bold bg-cyan-500/10 px-2 py-1 rounded">{m.id}</span>
                    </div>
                    <p className="text-slate-400 text-sm">
                      <span className="text-slate-500 font-bold">Acceptance Criteria:</span> {m.criteria}
                    </p>
                  </div>
                ))}
             </div>

             <div className="p-6 bg-cyan-950/20 border border-cyan-900/30 rounded-xl mt-12">
               <h3 className="text-xl font-bold text-cyan-400 mb-4">Packaging Strategy</h3>
               <div className="grid md:grid-cols-2 gap-4 text-sm">
                 <div className="space-y-1">
                   <p className="font-bold text-slate-200 underline">Release Artifacts</p>
                    <ul className="list-disc list-inside text-slate-400">
                      <li>PulseDeck_v1.1.0_Portable.zip</li>
                      <li>PulseDeck_v1.1.0_Setup.exe (NSIS)</li>
                      <li>PulseDeck_v1.1.0_x64.msi</li>
                    </ul>
                 </div>
                 <div className="space-y-1">
                   <p className="font-bold text-slate-200 underline">CI/CD Pipeline</p>
                   <p className="text-slate-400">GitHub Actions → .NET Publish → CodeSign → GitHub Release Assets</p>
                 </div>
               </div>
             </div>
          </div>
        );

      default:
        return null;
    }
  };

  return (
    <div className="min-h-screen flex flex-col md:flex-row bg-slate-950">
      {/* Sidebar Navigation */}
      <aside className="w-full md:w-72 bg-slate-900 border-r border-slate-800 flex flex-col p-6 sticky top-0 md:h-screen z-50">
        <div className="flex flex-col mb-10">
          <div className="flex items-center gap-3 mb-2">
            <div className="w-10 h-10 bg-cyan-600 rounded-lg flex items-center justify-center shadow-lg shadow-cyan-900/20">
              <svg className="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 19V6l12-3v13M9 19c0 1.105-1.343 2-3 2s-3-.895-3-2 1.343-2 3-2 3 .895 3 2zm12-3c0 1.105-1.343 2-3 2s-3-.895-3-2 1.343-2 3-2 3 .895 3 2zM9 10l12-3"/></svg>
            </div>
            <h1 className="text-xl font-bold retro-font tracking-tighter text-white uppercase">{BLUEPRINT_CONTENT.executive.name}</h1>
          </div>
          <a 
            href={`https://${BLUEPRINT_CONTENT.executive.website}`} 
            target="_blank" 
            rel="noopener noreferrer"
            className="text-[10px] text-cyan-500 mono font-bold hover:underline ml-1"
          >
            {BLUEPRINT_CONTENT.executive.website}
          </a>
        </div>

        <nav className="flex-1 space-y-1">
          {SECTIONS.map((section) => (
            <button
              key={section.id}
              onClick={() => setActiveSection(section.id)}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg text-sm font-semibold transition-all ${
                activeSection === section.id 
                  ? 'bg-cyan-600 text-white shadow-lg shadow-cyan-900/30' 
                  : 'text-slate-400 hover:bg-slate-800 hover:text-slate-200'
              }`}
            >
              <span className="text-lg">{section.icon}</span>
              {section.title}
            </button>
          ))}
        </nav>

        <div className="mt-10 pt-6 border-t border-slate-800">
          <p className="text-[10px] text-slate-500 uppercase tracking-widest font-bold">BY {BLUEPRINT_CONTENT.executive.creator}</p>
          <p className="text-[10px] text-slate-600 mono mb-4">v{BLUEPRINT_CONTENT.executive.version}</p>
          <div className="flex items-center gap-2">
            <div className="w-2 h-2 rounded-full bg-green-500 animate-pulse"></div>
            <span className="text-xs text-slate-400 mono">Status: Ready to Build</span>
          </div>
        </div>
      </aside>

      {/* Main Content Area */}
      <main className="flex-1 p-6 md:p-12 overflow-y-auto max-w-6xl mx-auto">
        <div className="mb-6 flex items-center justify-between">
          <div className="text-xs font-bold text-slate-500 uppercase tracking-widest">
            PulseDeck v{BLUEPRINT_CONTENT.executive.version} / {SECTIONS.find(s => s.id === activeSection)?.title}
          </div>
          <div className="hidden md:flex gap-4">
             <button className="px-4 py-1.5 rounded-full border border-slate-800 text-xs font-bold text-slate-400 hover:bg-slate-800 transition-colors">
               EXPORT BLUEPRINT
             </button>
          </div>
        </div>
        {renderContent()}
      </main>
    </div>
  );
};

export default App;
