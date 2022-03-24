using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TWCore;
using TWCore.Diagnostics.Log;
using TWCore.Diagnostics.Log.Storages;
using TWCore.Diagnostics.Status;
using TWCore.Net.Multicast;
using TWCore.Serialization;
using static Agsw.Peninsular.Api.Middlewares.NativeMethods;

namespace Agsw.Peninsular.Api.Middlewares
{
	/// <inheritdoc />
	/// <summary>
	/// Writes a simple log file
	/// </summary>
	[StatusName("Notepad Log")]
	public class NotepadLogStorage : ILogStorage
	{
		/// <summary>
		/// All file log storage writers
		/// </summary>
		private static readonly ConcurrentDictionary<string, StreamWriter> LogStreams = new ConcurrentDictionary<string, StreamWriter>();
		private static readonly ConcurrentStack<StringBuilder> StringBuilderPool = new ConcurrentStack<StringBuilder>();
		private volatile bool _firstWrite = true;
		private Timer _flushTimer;
		private int _shouldFlush;
		

		#region .ctor
				/// <summary>
		/// Writes a simple log file
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public NotepadLogStorage()
		{
			
		}

		/// <summary>
		/// Destructor
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		~NotepadLogStorage()
		{
			Core.Status.DeAttachObject(this);
			Dispose();
		}
		#endregion
		
		/// <inheritdoc />
		/// <summary>
		/// Writes a log item to the storage
		/// </summary>
		/// <param name="item">Log Item</param>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task WriteAsync(ILogItem item)
		{
			if (!StringBuilderPool.TryPop(out var strBuffer))
				strBuffer = new StringBuilder();
			if (_firstWrite)
			{
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine("-.");
				_firstWrite = false;
			}
			strBuffer.Append(item.Timestamp.GetTimeSpanFormat());
			strBuffer.AppendFormat("{0, 11}: ", item.Level);

			if (!string.IsNullOrEmpty(item.GroupName))
				strBuffer.Append(item.GroupName + " - ");

			if (!string.IsNullOrEmpty(item.TypeName))
				strBuffer.Append("<" + item.TypeName + "> ");

			if (!string.IsNullOrEmpty(item.Code))
				strBuffer.Append("[" + item.Code + "] ");

			strBuffer.Append(item.Message);

			if (item.Exception != null)
			{
				strBuffer.Append("\r\nExceptions:\r\n");
			}
			var buffer = strBuffer.ToString();
			strBuffer.Clear();
			StringBuilderPool.Push(strBuffer);
			// Write
			WriteToNotepad(buffer + "\r\n");
			Interlocked.Exchange(ref _shouldFlush, 1);
		}
		/// <inheritdoc />
		/// <summary>
		/// Writes a log item empty line
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public async Task WriteEmptyLineAsync()
		{
			// Write
			WriteToNotepad("\r\n");

			Interlocked.Exchange(ref _shouldFlush, 1);
		}
		/// <summary>
		/// Writes a group metadata item to the storage
		/// </summary>
		/// <param name="item">Group metadata item</param>
		/// <returns>Task process</returns>
		public async Task WriteAsync(IGroupMetadata item)
		{
			if (!StringBuilderPool.TryPop(out var strBuffer))
				strBuffer = new StringBuilder();
			if (_firstWrite)
			{
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine();
				strBuffer.AppendLine("-.");
				_firstWrite = false;
			}
			if (item == null || string.IsNullOrWhiteSpace(item.GroupName)) return;

			strBuffer.Append(item.Timestamp.GetTimeSpanFormat());
			strBuffer.AppendFormat("{0, 11}: ", "GroupInfo");
			strBuffer.Append(item.GroupName + " | ");
			if (item.Items != null)
			{
				strBuffer.Append("[");
				var count = item.Items.Length;
				for (var i = 0; i < count; i++)
				{
					var keyValue = item.Items[i];
					strBuffer.AppendFormat("{0} = {1}", keyValue.Key, keyValue.Value);
					if (i < count - 1)
						strBuffer.Append(", ");
				}
				strBuffer.Append("] ");
			}
			var message = strBuffer.ToString();
			strBuffer.Clear();
			StringBuilderPool.Push(strBuffer);

			// Write
			WriteToNotepad(message+"\r\n");

			Interlocked.Exchange(ref _shouldFlush, 1);
		}

		/// <inheritdoc />
		/// <summary>
		/// Dispose the current object resources
		/// </summary>
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			try
			{
				_flushTimer?.Dispose();
				_flushTimer = null;
			}
			catch
			{
				// ignored
			}
		}




		static void WriteToNotepad(string message)
		{
			var (kind, hwnd) = WindowFinder.FindNotepadWindow();
					SendMessage(hwnd, EM_REPLACESEL, (IntPtr)1, message);
		}
	}

	static class WindowFinder
	{
		public static (WindowKind kind, IntPtr hwnd) FindNotepadWindow()
		{
			sb = sb ?? new StringBuilder(4096);

			try
			{
				FindMainWindow();
				return (windowKind, handle);
			}
			finally
			{
				handle = IntPtr.Zero;
				sb.Clear();
				windowKind = WindowKind.Invalid;
			}
		}

		static IntPtr FindMainWindow()
		{
			NativeMethods.EnumWindows(enumWindowsDelegate, IntPtr.Zero);
			return handle;
		}

		static NativeMethods.EnumWindowsDelegate enumWindowsDelegate = new NativeMethods.EnumWindowsDelegate(EnumWindowsCallback);

		static bool EnumWindowsCallback(IntPtr hWnd, IntPtr lParam)
		{
			var result = NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
			if (result < 0)
			{
				throw new Win32Exception(result);
			}

			WindowFinder.handle = hWnd;

			if (sb.Length > 0 && sb[0] == '*')
			{
				// Notepad and Notepad++ both mark dirty documents by adding a leading asterisk to the window name.
				sb.Remove(0, 1);
			}

			if (IsKnownNotepadWindow(sb.ToString()))
			{
				return false;
			}
			return true;
		}

		[ThreadStatic]
		static IntPtr handle;

		[ThreadStatic]
		static WindowKind windowKind;

		[ThreadStatic]
		static StringBuilder sb;

		static Regex notepadPlusPlusRegex = new Regex(@"^new \d+ - Notepad\+\+$", RegexOptions.Compiled);

		static bool IsKnownNotepadWindow(string titleText)
		{
			switch (titleText)
			{
				case "Sin título: Bloc de notas":
					windowKind = WindowKind.Notepad;
					handle = NativeMethods.FindWindowEx(handle, IntPtr.Zero, "EDIT", null);
					return true;
			}

			if (notepadPlusPlusRegex.IsMatch(titleText))
			{
				windowKind = WindowKind.NotepadPlusPlus;
				handle = NativeMethods.FindWindowEx(handle, IntPtr.Zero, "Scintilla", null);
				return true;
			}

			return false;
		}
	}

	public enum WindowKind
	{
		Invalid,
		Notepad,
		NotepadPlusPlus
	}

	public static class NativeMethods
	{
		[DllImport("User32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("User32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr FindWindowEx(IntPtr hWndParent, IntPtr hWndChildAfter, string lpszClass, string lpszWindow);

		public const int EM_REPLACESEL = 0x00C2;

		[DllImport("User32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);

		public const int SCI_ADDTEXT = 2001;

		[DllImport("User32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		public delegate bool EnumWindowsDelegate(IntPtr hWnd, IntPtr lParam);

		[DllImport("user32.dll")]
		public static extern bool EnumWindows(EnumWindowsDelegate lpEnumFunc, IntPtr lParam);

		[DllImport("User32.dll")]
		public static extern int GetWindowText(IntPtr hWndParent, StringBuilder sb, int maxCount);

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, int flAllocationType, int flProtect);

		public const int MEM_COMMIT = 0x00001000;
		public const int MEM_RESERVE = 0x00002000;
		public const int MEM_RELEASE = 0x8000;
		public const int PAGE_READWRITE = 0x04;

		[DllImport("kernel32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, int dwFreeType);

		[DllImport("User32.dll")]
		public static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesWritten);
	}
}
