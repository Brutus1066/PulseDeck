
import React from 'react';

interface Props {
  code: string;
  language?: string;
}

const CodeSnippet: React.FC<Props> = ({ code, language = 'csharp' }) => {
  return (
    <div className="bg-slate-900 border border-slate-700 rounded-md overflow-hidden my-4">
      <div className="bg-slate-800 px-4 py-2 border-b border-slate-700 flex justify-between items-center">
        <span className="text-xs font-bold text-slate-400 uppercase">{language}</span>
        <button 
          onClick={() => navigator.clipboard.writeText(code)}
          className="text-xs text-cyan-500 hover:text-cyan-400 transition-colors"
        >
          COPY
        </button>
      </div>
      <pre className="p-4 overflow-x-auto mono text-sm leading-relaxed text-slate-300">
        <code>{code.trim()}</code>
      </pre>
    </div>
  );
};

export default CodeSnippet;
