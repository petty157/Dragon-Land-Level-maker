using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DragonLand.LevelMaker
{
    // Synchronous Unity scene operations cannot repaint the maker window while
    // loading. Unity's native progress window remains visible during that work.
    internal sealed class EditorOperation : IDisposable
    {
        static readonly Stack<EditorOperation> active = new Stack<EditorOperation>();
        readonly string title;
        string message;
        float progress;
        bool disposed;

        internal EditorOperation(string title, string message)
        {
            this.title = title; this.message = message; progress = .05f;
            active.Push(this); Draw();
        }
        void Draw() { EditorUtility.DisplayProgressBar(title, message, progress); }
        internal static void Report(string message, float progress)
        {
            if (active.Count == 0) return;
            EditorOperation current = active.Peek();
            current.message = message; current.progress = Mathf.Clamp01(progress); current.Draw();
        }
        internal static void BeforeDialog() { EditorUtility.ClearProgressBar(); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (active.Count > 0 && ReferenceEquals(active.Peek(), this)) active.Pop();
            if (active.Count == 0) EditorUtility.ClearProgressBar(); else active.Peek().Draw();
        }
    }
}
