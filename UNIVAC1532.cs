using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;

namespace mk152
{
	// Token: 0x0200000D RID: 13
	public partial class UNIVAC1532 : Form
	{
		// Token: 0x060000AE RID: 174 RVA: 0x0015207C File Offset: 0x0015047C
		[DebuggerNonUserCode]
		public UNIVAC1532()
		{
			base.Load += this.UNIVAC1532_Load;
			List<WeakReference> _ENCList = UNIVAC1532.__ENCList;
			lock (_ENCList)
			{
				UNIVAC1532.__ENCList.Add(new WeakReference(this));
			}
			this.InitializeComponent();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00152F3C File Offset: 0x0015133C
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00152F54 File Offset: 0x00151354
		internal virtual RichTextBox KSR35
		{
			[DebuggerNonUserCode]
			get
			{
				return this._KSR35;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.KSR35_TextChanged);
				KeyPressEventHandler keyPressEventHandler = new KeyPressEventHandler(this.KSR35_KeyPress);
				bool flag = this._KSR35 != null;
				if (flag)
				{
					this._KSR35.TextChanged -= eventHandler;
					this._KSR35.KeyPress -= keyPressEventHandler;
				}
				this._KSR35 = value;
				flag = this._KSR35 != null;
				if (flag)
				{
					this._KSR35.TextChanged += eventHandler;
					this._KSR35.KeyPress += keyPressEventHandler;
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00152FDC File Offset: 0x001513DC
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00152FF4 File Offset: 0x001513F4
		public virtual TextBox REG_OUTPUT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._REG_OUTPUT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._REG_OUTPUT = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00153000 File Offset: 0x00151400
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00153018 File Offset: 0x00151418
		public virtual TextBox REG_INPUT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._REG_INPUT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._REG_INPUT = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00153024 File Offset: 0x00151424
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0015303C File Offset: 0x0015143C
		public virtual ListBox CHANNEL
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CHANNEL;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CHANNEL_SelectedIndexChanged);
				MouseEventHandler mouseEventHandler = new MouseEventHandler(this.CHANNEL_MouseClick);
				bool flag = this._CHANNEL != null;
				if (flag)
				{
					this._CHANNEL.SelectedIndexChanged -= eventHandler;
					this._CHANNEL.MouseClick -= mouseEventHandler;
				}
				this._CHANNEL = value;
				flag = this._CHANNEL != null;
				if (flag)
				{
					this._CHANNEL.SelectedIndexChanged += eventHandler;
					this._CHANNEL.MouseClick += mouseEventHandler;
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x001530C4 File Offset: 0x001514C4
		// (set) Token: 0x060000BA RID: 186 RVA: 0x001530DC File Offset: 0x001514DC
		public virtual Button PRINTER
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PRINTER;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PRINTER_Click);
				bool flag = this._PRINTER != null;
				if (flag)
				{
					this._PRINTER.Click -= eventHandler;
				}
				this._PRINTER = value;
				flag = this._PRINTER != null;
				if (flag)
				{
					this._PRINTER.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0015313C File Offset: 0x0015153C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00153154 File Offset: 0x00151554
		public virtual Button PUNCH
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PUNCH;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PUNCH_Click);
				bool flag = this._PUNCH != null;
				if (flag)
				{
					this._PUNCH.Click -= eventHandler;
				}
				this._PUNCH = value;
				flag = this._PUNCH != null;
				if (flag)
				{
					this._PUNCH.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BD RID: 189 RVA: 0x001531B4 File Offset: 0x001515B4
		// (set) Token: 0x060000BE RID: 190 RVA: 0x001531CC File Offset: 0x001515CC
		public virtual Button KEYBOARD
		{
			[DebuggerNonUserCode]
			get
			{
				return this._KEYBOARD;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.KEYBOARD_Click);
				bool flag = this._KEYBOARD != null;
				if (flag)
				{
					this._KEYBOARD.Click -= eventHandler;
				}
				this._KEYBOARD = value;
				flag = this._KEYBOARD != null;
				if (flag)
				{
					this._KEYBOARD.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0015322C File Offset: 0x0015162C
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00153244 File Offset: 0x00151644
		public virtual Button READER
		{
			[DebuggerNonUserCode]
			get
			{
				return this._READER;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.READER_Click);
				bool flag = this._READER != null;
				if (flag)
				{
					this._READER.Click -= eventHandler;
				}
				this._READER = value;
				flag = this._READER != null;
				if (flag)
				{
					this._READER.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x001532A4 File Offset: 0x001516A4
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x001532BC File Offset: 0x001516BC
		internal virtual Label Label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label1 = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x001532C8 File Offset: 0x001516C8
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x001532E0 File Offset: 0x001516E0
		internal virtual Label Label2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label2 = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x001532EC File Offset: 0x001516EC
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00153304 File Offset: 0x00151704
		internal virtual Label Label3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label3 = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00153310 File Offset: 0x00151710
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00153328 File Offset: 0x00151728
		internal virtual Label Label4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label4_Click);
				bool flag = this._Label4 != null;
				if (flag)
				{
					this._Label4.Click -= eventHandler;
				}
				this._Label4 = value;
				flag = this._Label4 != null;
				if (flag)
				{
					this._Label4.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00153388 File Offset: 0x00151788
		// (set) Token: 0x060000CA RID: 202 RVA: 0x001533A0 File Offset: 0x001517A0
		public virtual Timer Timer1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Timer1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Timer1_Tick);
				bool flag = this._Timer1 != null;
				if (flag)
				{
					this._Timer1.Tick -= eventHandler;
				}
				this._Timer1 = value;
				flag = this._Timer1 != null;
				if (flag)
				{
					this._Timer1.Tick += eventHandler;
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00153400 File Offset: 0x00151800
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00153418 File Offset: 0x00151818
		internal virtual CheckBox CheckBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CheckBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._CheckBox1 = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00153424 File Offset: 0x00151824
		// (set) Token: 0x060000CE RID: 206 RVA: 0x0015343C File Offset: 0x0015183C
		public virtual Button CLR_TEXT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CLR_TEXT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CLR_TEXT_Click);
				bool flag = this._CLR_TEXT != null;
				if (flag)
				{
					this._CLR_TEXT.Click -= eventHandler;
				}
				this._CLR_TEXT = value;
				flag = this._CLR_TEXT != null;
				if (flag)
				{
					this._CLR_TEXT.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0015349C File Offset: 0x0015189C
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x001534B4 File Offset: 0x001518B4
		public virtual Button CLEAR
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CLEAR;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CLEAR_Click);
				bool flag = this._CLEAR != null;
				if (flag)
				{
					this._CLEAR.Click -= eventHandler;
				}
				this._CLEAR = value;
				flag = this._CLEAR != null;
				if (flag)
				{
					this._CLEAR.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00153514 File Offset: 0x00151914
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x0015352C File Offset: 0x0015192C
		internal virtual TextBox FIL
		{
			[DebuggerNonUserCode]
			get
			{
				return this._FIL;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.FIL_TextChanged);
				bool flag = this._FIL != null;
				if (flag)
				{
					this._FIL.TextChanged -= eventHandler;
				}
				this._FIL = value;
				flag = this._FIL != null;
				if (flag)
				{
					this._FIL.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0015358C File Offset: 0x0015198C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x001535A4 File Offset: 0x001519A4
		internal virtual CheckBox SerialOut
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SerialOut;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Serial_CheckedChanged);
				bool flag = this._SerialOut != null;
				if (flag)
				{
					this._SerialOut.CheckedChanged -= eventHandler;
				}
				this._SerialOut = value;
				flag = this._SerialOut != null;
				if (flag)
				{
					this._SerialOut.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00153604 File Offset: 0x00151A04
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x0015361C File Offset: 0x00151A1C
		internal virtual SerialPort SerialPort1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SerialPort1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SerialPort1 = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00153628 File Offset: 0x00151A28
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00153640 File Offset: 0x00151A40
		internal virtual Button File
		{
			[DebuggerNonUserCode]
			get
			{
				return this._File;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.File_Click);
				bool flag = this._File != null;
				if (flag)
				{
					this._File.Click -= eventHandler;
				}
				this._File = value;
				flag = this._File != null;
				if (flag)
				{
					this._File.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x001536A0 File Offset: 0x00151AA0
		// (set) Token: 0x060000DA RID: 218 RVA: 0x001536B8 File Offset: 0x00151AB8
		internal virtual OpenFileDialog OpenFileDialog1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._OpenFileDialog1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._OpenFileDialog1 = value;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x001536C4 File Offset: 0x00151AC4
		private void CHANNEL_MouseClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x001536C8 File Offset: 0x00151AC8
		private void CHANNEL_SelectedIndexChanged(object sender, EventArgs e)
		{
			checked
			{
				Module1.CONSOLE_CHAN = (byte)Math.Round(Conversion.Val("&O" + this.CHANNEL.Text));
				bool flag = Module1.CONSOLE_CHAN > 7;
				if (flag)
				{
					Module1.UPPER = 128;
				}
				else
				{
					Module1.UPPER = 0;
				}
				Module1.IN_IACW = (byte)(Module1.UPPER + 49 + 2 * Module1.CONSOLE_CHAN);
				Module1.OUT_IACW = (byte)(Module1.UPPER + 33 + 2 * Module1.CONSOLE_CHAN);
				Module1.EXF_IACW = (byte)(Module1.UPPER + 17 + 2 * Module1.CONSOLE_CHAN);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00153760 File Offset: 0x00151B60
		private void PUNCH_OUT()
		{
			bool flag = Module1.OUT_ACTIVE[(int)Module1.CONSOLE_CHAN];
			if (flag)
			{
				Module1.D = (long)Module1.MEM[Module1.MEM[(int)Module1.OUT_IACW]];
				FileSystem.PrintLine(9, new object[] { Module1.D });
				checked
				{
					Module1.PWORDS[1] = (byte)Module1.D;
					flag = this.SerialOut.Checked;
					if (flag)
					{
						this.SerialPort1.WriteLine(Conversions.ToString(Module1.D));
					}
					this.REG_OUTPUT.Text = Support.Format(Module1.D, "000", FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
					flag = Module1.MEM[(int)Module1.OUT_IACW] == Module1.MEM[(int)(Module1.OUT_IACW - 1)];
					if (flag)
					{
						Module1.OUT_ACTIVE[(int)Module1.CONSOLE_CHAN] = false;
					}
					Module1.MEM[(int)Module1.OUT_IACW] = Module1.MEM[(int)Module1.OUT_IACW] + 1;
				}
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00153850 File Offset: 0x00151C50
		public void PRINTER_OUT()
		{
			bool flag = Module1.OUT_ACTIVE[(int)Module1.CONSOLE_CHAN];
			checked
			{
				if (flag)
				{
					Module1.D2 = (uint)Module1.MEM[Module1.MEM[(int)Module1.OUT_IACW]];
					Module1.D2 = (uint)(unchecked((ulong)Module1.D2) & (ulong)Conversions.ToLong("&O177"));
					Module1.USB_BYTE = (byte)Module1.D2;
					unchecked
					{
						Module1.D = (long)((ulong)Module1.D2);
						flag = ((ulong)Module1.D2 == 13UL) & this.CheckBox1.Checked;
						if (flag)
						{
							Module1.D2 = 32U;
						}
					}
					Module1.LETTER = Strings.Chr((int)Module1.D2);
					this.KSR35.Text = this.KSR35.Text + Conversions.ToString(Module1.LETTER);
					this.KSR35.Select(this.KSR35.Text.Length, 0);
					Module1.D2 = Conversions.ToUInteger(Conversion.Oct(Module1.D2));
					this.REG_OUTPUT.Text = Support.Format(Module1.D2, "000", FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
					flag = this.SerialOut.Checked;
					if (flag)
					{
						this.SerialPort1.Write("A");
					}
					flag = Module1.MEM[(int)Module1.OUT_IACW] == Module1.MEM[(int)(Module1.OUT_IACW - 1)];
					if (flag)
					{
						Module1.OUT_ACTIVE[(int)Module1.CONSOLE_CHAN] = false;
					}
					Module1.MEM[(int)Module1.OUT_IACW] = Module1.MEM[(int)Module1.OUT_IACW] + 1;
				}
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x001539C8 File Offset: 0x00151DC8
		private void KEYBOARD_IN()
		{
			this.KSR35.Select(this.KSR35.Text.Length, 0);
			bool flag = Module1.IN_ACTIVE[(int)Module1.CONSOLE_CHAN] & Module1.NEW_BYTE;
			checked
			{
				if (flag)
				{
					Module1.MEM[Module1.MEM[(int)Module1.IN_IACW]] = Module1.IN_BYTE;
					Module1.D2 = Conversions.ToUInteger(Conversion.Oct(Module1.IN_BYTE));
					Module1.USB_BYTE = (byte)Module1.D2;
					Module1.NEW_BYTE = false;
					this.REG_INPUT.Text = Support.Format(Module1.D2, "000", FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
					flag = Module1.MEM[(int)Module1.IN_IACW] == Module1.MEM[(int)(Module1.IN_IACW - 1)];
					if (flag)
					{
						Module1.IN_ACTIVE[(int)Module1.CONSOLE_CHAN] = false;
					}
					Module1.MEM[(int)Module1.IN_IACW] = Module1.MEM[(int)Module1.IN_IACW] + 1;
				}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00153AB0 File Offset: 0x00151EB0
		public void READER_IN()
		{
			bool flag = Module1.IN_ACTIVE[(int)Module1.CONSOLE_CHAN];
			if (flag)
			{
				bool flag2 = Module1.NEW_FILE & !Module1.OLD_FUNCTION_READ;
				if (flag2)
				{
					FileSystem.FileOpen(1, Module1.TAPE_FILE, OpenMode.Input, OpenAccess.Default, OpenShare.Default, -1);
					Module1.NEW_FILE = false;
				}
				flag2 = FileSystem.EOF(1);
				if (flag2)
				{
					this.FIL.Text = "Tape Error";
				}
				else
				{
					FileSystem.Input(1, ref Module1.IN_LINE);
					Module1.IN_BYTE = Conversions.ToInteger(Module1.IN_LINE);
					this.READER_TRANSFER();
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00153B3C File Offset: 0x00151F3C
		private void READER_TRANSFER()
		{
			bool flag = Module1.IN_ACTIVE[(int)Module1.CONSOLE_CHAN];
			checked
			{
				if (flag)
				{
					Module1.D2 = Conversions.ToUInteger(Conversion.Oct(Module1.IN_BYTE));
					this.REG_INPUT.Text = Support.Format(Module1.D2, "000", FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
					flag = Module1.MEM[(int)Module1.IN_IACW] == Module1.MEM[(int)(Module1.IN_IACW - 1)];
					if (flag)
					{
						Module1.IN_ACTIVE[(int)Module1.CONSOLE_CHAN] = false;
					}
					Module1.MEM[(int)Module1.IN_IACW] = Module1.MEM[(int)Module1.IN_IACW] + 1;
					Module1.MEM[Module1.MEM[(int)Module1.IN_IACW] - 1] = Module1.IN_BYTE;
				}
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00153BF0 File Offset: 0x00151FF0
		private void ONLINE()
		{
			this.CONTROL();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00153BFC File Offset: 0x00151FFC
		public void CONTROL()
		{
			bool flag = Module1.EXF_ACTIVE[(int)Module1.CONSOLE_CHAN];
			checked
			{
				bool flag2;
				if (flag)
				{
					Module1.OUT_BYTE = Module1.MEM[Module1.MEM[(int)Module1.EXF_IACW]];
					Module1.D2 = Conversions.ToUInteger(Conversion.Oct(Module1.OUT_BYTE));
					Module1.D2 = (uint)(unchecked((ulong)Module1.D2) & (ulong)Conversions.ToLong("&O377"));
					this.REG_OUTPUT.Text = Support.Format(Module1.D2, "000000", FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
					flag = Module1.MEM[(int)Module1.EXF_IACW] == Module1.MEM[(int)(Module1.EXF_IACW - 1)];
					if (flag)
					{
						Module1.EXF_ACTIVE[(int)Module1.CONSOLE_CHAN] = false;
					}
					Module1.MEM[(int)Module1.EXF_IACW] = Module1.MEM[(int)Module1.EXF_IACW] + 1;
					flag = this.READER.BackColor == Color.OrangeRed;
					if (flag)
					{
						Module1.OLD_FUNCTION_READ = true;
					}
					this.READER.BackColor = Color.LightGray;
					this.PUNCH.BackColor = Color.LightGray;
					this.KEYBOARD.BackColor = Color.LightGray;
					this.PRINTER.BackColor = Color.LightGray;
					flag = Module1.OUT_BYTE == 9;
					if (flag)
					{
						Module1.NEW_FILE = false;
						FileSystem.FileClose(new int[] { 1 });
						FileSystem.FileClose(new int[] { 9 });
					}
					flag = (Module1.OUT_BYTE == 13) | (Module1.OUT_BYTE == 5);
					if (flag)
					{
						this.PUNCH.BackColor = Color.OrangeRed;
						flag = Operators.CompareString(this.FIL.Text, "", false) == 0;
						if (flag)
						{
							this.FIL.Text = "PAPER";
						}
						Module1.TAPE_FILE = this.FIL.Text;
						FileSystem.FileOpen(9, Module1.TAPE_FILE, OpenMode.Append, OpenAccess.Default, OpenShare.Default, -1);
					}
					flag = (Module1.OUT_BYTE == 11) | (Module1.OUT_BYTE == 3);
					if (flag)
					{
						this.PRINTER.BackColor = Color.OrangeRed;
						this.PRINTER_OUT();
					}
					flag = (Module1.OUT_BYTE == 105) | (Module1.OUT_BYTE == 104);
					if (flag)
					{
						flag2 = Operators.CompareString(this.FIL.Text, "", false) == 0;
						if (flag2)
						{
							Interaction.MsgBox("mount Tape and select Reader", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							this.READER.BackColor = Color.OrangeRed;
							Module1.TAPE_FILE = this.FIL.Text;
							Module1.NEW_FILE = true;
						}
					}
					flag2 = (Module1.OUT_BYTE == 25) | (Module1.OUT_BYTE == 27);
					if (flag2)
					{
						this.KEYBOARD.BackColor = Color.OrangeRed;
						this.PRINTER.BackColor = Color.OrangeRed;
					}
				}
				flag2 = this.KEYBOARD.BackColor == Color.OrangeRed;
				if (flag2)
				{
					this.Timer1.Interval = 110;
					this.KEYBOARD_IN();
				}
				flag2 = this.PRINTER.BackColor == Color.OrangeRed;
				if (flag2)
				{
					this.Timer1.Interval = 110;
					this.PRINTER_OUT();
				}
				flag2 = this.READER.BackColor == Color.OrangeRed;
				if (flag2)
				{
					this.Timer1.Interval = 20;
					this.READER_IN();
				}
				flag2 = this.PUNCH.BackColor == Color.OrangeRed;
				if (flag2)
				{
					this.Timer1.Interval = 20;
					this.PUNCH_OUT();
				}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00153F6C File Offset: 0x0015236C
		private void UNIVAC1532_Load(object sender, EventArgs e)
		{
			this.KSR35.Focus();
			Module1.CONSOLE_CHAN = 0;
			bool flag = Module1.CONSOLE_CHAN > 7;
			if (flag)
			{
				Module1.UPPER = 200;
			}
			else
			{
				Module1.UPPER = 0;
			}
			checked
			{
				Module1.IN_IACW = (byte)(Module1.UPPER + 49 + 2 * Module1.CONSOLE_CHAN);
				Module1.OUT_IACW = (byte)(Module1.UPPER + 33 + 2 * Module1.CONSOLE_CHAN);
				Module1.EXF_IACW = (byte)(Module1.UPPER + 17 + 2 * Module1.CONSOLE_CHAN);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00153FF0 File Offset: 0x001523F0
		private void PRINTER_Click(object sender, EventArgs e)
		{
			bool flag = this.PRINTER.BackColor == Color.LightGray;
			if (flag)
			{
				this.PRINTER.BackColor = Color.OrangeRed;
			}
			else
			{
				this.PRINTER.BackColor = Color.LightGray;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00154040 File Offset: 0x00152440
		private void PUNCH_Click(object sender, EventArgs e)
		{
			bool flag = this.PUNCH.BackColor == Color.LightGray;
			if (flag)
			{
				this.PUNCH.BackColor = Color.OrangeRed;
			}
			else
			{
				this.PUNCH.BackColor = Color.LightGray;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00154090 File Offset: 0x00152490
		private void KEYBOARD_Click(object sender, EventArgs e)
		{
			bool flag = this.KEYBOARD.BackColor == Color.LightGray;
			if (flag)
			{
				this.KEYBOARD.BackColor = Color.OrangeRed;
			}
			else
			{
				this.KEYBOARD.BackColor = Color.LightGray;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x001540E0 File Offset: 0x001524E0
		private void READER_Click(object sender, EventArgs e)
		{
			bool flag = this.READER.BackColor == Color.LightGray;
			if (flag)
			{
				this.READER.BackColor = Color.OrangeRed;
				Module1.NEW_FILE = true;
			}
			else
			{
				this.READER.BackColor = Color.LightGray;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00154134 File Offset: 0x00152534
		private void KSR35_KeyPress(object sender, KeyPressEventArgs e)
		{
			Module1.IN_BYTE = Strings.Asc(e.KeyChar);
			Module1.NEW_BYTE = true;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00154150 File Offset: 0x00152550
		private void FILE_TextChanged(object sender, EventArgs e)
		{
			FileSystem.FileClose(new int[] { 1 });
			FileSystem.FileClose(new int[] { 9 });
			Module1.OLD_FUNCTION_READ = false;
			Module1.NEW_FILE = true;
			Module1.TAPE_FILE = this.FIL.Text;
			Module1.MOUSE_FILE = this.FIL.Text;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x001541B0 File Offset: 0x001525B0
		private void Timer1_Tick(object sender, EventArgs e)
		{
			this.CONTROL();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x001541BC File Offset: 0x001525BC
		private void KSR35_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x001541C0 File Offset: 0x001525C0
		private void CLR_TEXT_Click(object sender, EventArgs e)
		{
			this.KSR35.Text = "";
		}

		// Token: 0x060000EE RID: 238 RVA: 0x001541D8 File Offset: 0x001525D8
		private void Label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x001541DC File Offset: 0x001525DC
		private void CLEAR_Click(object sender, EventArgs e)
		{
			this.READER.BackColor = Color.LightGray;
			this.PUNCH.BackColor = Color.LightGray;
			this.KEYBOARD.BackColor = Color.LightGray;
			this.PRINTER.BackColor = Color.LightGray;
			Module1.TAPE_FILE = "";
			this.REG_INPUT.Text = "";
			this.REG_OUTPUT.Text = "";
			this.FIL.Text = "";
			Module1.OLD_FUNCTION_READ = false;
			Module1.NEW_FILE = true;
			FileSystem.FileClose(new int[] { 1 });
			FileSystem.FileClose(new int[] { 9 });
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x001542A0 File Offset: 0x001526A0
		private void Serial_CheckedChanged(object sender, EventArgs e)
		{
			this.SerialPort1.Open();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x001542B0 File Offset: 0x001526B0
		private void FIL_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x001542B4 File Offset: 0x001526B4
		private void File_Click(object sender, EventArgs e)
		{
			this.OpenFileDialog1.InitialDirectory = "C:\\1219B\\PROG";
			this.OpenFileDialog1.Title = "Select a File";
			this.OpenFileDialog1.FileName = "";
			bool flag = this.OpenFileDialog1.ShowDialog() != DialogResult.Cancel;
			if (flag)
			{
				this.FIL.Text = this.OpenFileDialog1.FileName;
			}
			else
			{
				this.FIL.Text = "";
			}
		}

		// Token: 0x04000091 RID: 145
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000093 RID: 147
		[AccessedThroughProperty("KSR35")]
		private RichTextBox _KSR35;

		// Token: 0x04000094 RID: 148
		[AccessedThroughProperty("REG_OUTPUT")]
		private TextBox _REG_OUTPUT;

		// Token: 0x04000095 RID: 149
		[AccessedThroughProperty("REG_INPUT")]
		private TextBox _REG_INPUT;

		// Token: 0x04000096 RID: 150
		[AccessedThroughProperty("CHANNEL")]
		private ListBox _CHANNEL;

		// Token: 0x04000097 RID: 151
		[AccessedThroughProperty("PRINTER")]
		private Button _PRINTER;

		// Token: 0x04000098 RID: 152
		[AccessedThroughProperty("PUNCH")]
		private Button _PUNCH;

		// Token: 0x04000099 RID: 153
		[AccessedThroughProperty("KEYBOARD")]
		private Button _KEYBOARD;

		// Token: 0x0400009A RID: 154
		[AccessedThroughProperty("READER")]
		private Button _READER;

		// Token: 0x0400009B RID: 155
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400009C RID: 156
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400009D RID: 157
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400009E RID: 158
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x0400009F RID: 159
		[AccessedThroughProperty("Timer1")]
		private Timer _Timer1;

		// Token: 0x040000A0 RID: 160
		[AccessedThroughProperty("CheckBox1")]
		private CheckBox _CheckBox1;

		// Token: 0x040000A1 RID: 161
		[AccessedThroughProperty("CLR_TEXT")]
		private Button _CLR_TEXT;

		// Token: 0x040000A2 RID: 162
		[AccessedThroughProperty("CLEAR")]
		private Button _CLEAR;

		// Token: 0x040000A3 RID: 163
		[AccessedThroughProperty("FIL")]
		private TextBox _FIL;

		// Token: 0x040000A4 RID: 164
		[AccessedThroughProperty("SerialOut")]
		private CheckBox _SerialOut;

		// Token: 0x040000A5 RID: 165
		[AccessedThroughProperty("SerialPort1")]
		private SerialPort _SerialPort1;

		// Token: 0x040000A6 RID: 166
		[AccessedThroughProperty("File")]
		private Button _File;

		// Token: 0x040000A7 RID: 167
		[AccessedThroughProperty("OpenFileDialog1")]
		private OpenFileDialog _OpenFileDialog1;
	}
}
