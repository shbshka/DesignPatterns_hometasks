namespace Task2.Memento
{
    public class TextEditorHistory
    {
        private readonly List<TextEditorState> _states = [];
        private readonly List<TextEditorState> _undoneStates = [];

        private readonly TextEditor _editor;

        public TextEditorHistory(TextEditor editor)
        {
            _editor = editor;
        }

        public void Backup()
        {
            _states.Add(_editor.MakeSnapshot());
            _undoneStates.Clear();
        }

        public void Undo()
        {
            if (_states.Count <= 1)
            {
                return;
            }

            var prevState = _states[^1];
            _undoneStates.Add(prevState);
            _states.Remove(prevState);

            _editor.Restore(_states[^1]);
        }

        public void Redo()
        {
            if (_undoneStates.Count == 0)
            {
                return;
            }

            var undoneState = _undoneStates[^1];
            _states.Add(undoneState);
            _undoneStates.Remove(undoneState);

            _editor.Restore(undoneState);
        }
    }
}
