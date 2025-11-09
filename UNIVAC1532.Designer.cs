namespace mk152
{
	// Token: 0x0200000D RID: 13
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class UNIVAC1532 : global::System.Windows.Forms.Form
	{
		// Token: 0x060000AF RID: 175 RVA: 0x001520E8 File Offset: 0x001504E8
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				bool flag = disposing && this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00152138 File Offset: 0x00150538
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.REG_OUTPUT = new global::System.Windows.Forms.TextBox();
			this.REG_INPUT = new global::System.Windows.Forms.TextBox();
			this.KSR35 = new global::System.Windows.Forms.RichTextBox();
			this.CHANNEL = new global::System.Windows.Forms.ListBox();
			this.PRINTER = new global::System.Windows.Forms.Button();
			this.PUNCH = new global::System.Windows.Forms.Button();
			this.KEYBOARD = new global::System.Windows.Forms.Button();
			this.READER = new global::System.Windows.Forms.Button();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.CheckBox1 = new global::System.Windows.Forms.CheckBox();
			this.CLR_TEXT = new global::System.Windows.Forms.Button();
			this.CLEAR = new global::System.Windows.Forms.Button();
			this.FIL = new global::System.Windows.Forms.TextBox();
			this.SerialOut = new global::System.Windows.Forms.CheckBox();
			this.SerialPort1 = new global::System.IO.Ports.SerialPort(this.components);
			this.File = new global::System.Windows.Forms.Button();
			this.OpenFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.SuspendLayout();
			this.REG_OUTPUT.BackColor = global::System.Drawing.Color.Black;
			this.REG_OUTPUT.Font = new global::System.Drawing.Font("NUNB2OCT", 6f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.REG_OUTPUT.ForeColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			global::System.Windows.Forms.Control reg_OUTPUT = this.REG_OUTPUT;
			global::System.Drawing.Point point = new global::System.Drawing.Point(349, 36);
			reg_OUTPUT.Location = point;
			this.REG_OUTPUT.Name = "REG_OUTPUT";
			global::System.Windows.Forms.Control reg_OUTPUT2 = this.REG_OUTPUT;
			global::System.Drawing.Size size = new global::System.Drawing.Size(172, 15);
			reg_OUTPUT2.Size = size;
			this.REG_OUTPUT.TabIndex = 0;
			this.REG_OUTPUT.TabStop = false;
			this.REG_OUTPUT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.REG_INPUT.AllowDrop = true;
			this.REG_INPUT.BackColor = global::System.Drawing.Color.Black;
			this.REG_INPUT.Font = new global::System.Drawing.Font("NUNB2OCT", 6f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.REG_INPUT.ForeColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			global::System.Windows.Forms.Control reg_INPUT = this.REG_INPUT;
			point = new global::System.Drawing.Point(349, 1);
			reg_INPUT.Location = point;
			this.REG_INPUT.Name = "REG_INPUT";
			global::System.Windows.Forms.Control reg_INPUT2 = this.REG_INPUT;
			size = new global::System.Drawing.Size(173, 15);
			reg_INPUT2.Size = size;
			this.REG_INPUT.TabIndex = 1;
			this.REG_INPUT.TabStop = false;
			this.REG_INPUT.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.KSR35.AcceptsTab = true;
			this.KSR35.BackColor = global::System.Drawing.Color.FromArgb(255, 255, 192);
			this.KSR35.DetectUrls = false;
			this.KSR35.Font = new global::System.Drawing.Font("Lucida Console", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.KSR35.ForeColor = global::System.Drawing.Color.Black;
			global::System.Windows.Forms.Control ksr = this.KSR35;
			point = new global::System.Drawing.Point(12, 149);
			ksr.Location = point;
			this.KSR35.Name = "KSR35";
			global::System.Windows.Forms.Control ksr2 = this.KSR35;
			size = new global::System.Drawing.Size(519, 530);
			ksr2.Size = size;
			this.KSR35.TabIndex = 0;
			this.KSR35.Text = "";
			this.CHANNEL.BackColor = global::System.Drawing.Color.Black;
			this.CHANNEL.ForeColor = global::System.Drawing.Color.White;
			this.CHANNEL.FormattingEnabled = true;
			this.CHANNEL.Items.AddRange(new object[]
			{
				"00", "01", "02", "03", "04", "05", "06", "07", "10", "11",
				"12", "13", "14", "15", "16", "17"
			});
			global::System.Windows.Forms.Control channel = this.CHANNEL;
			point = new global::System.Drawing.Point(27, 73);
			channel.Location = point;
			this.CHANNEL.Name = "CHANNEL";
			global::System.Windows.Forms.Control channel2 = this.CHANNEL;
			size = new global::System.Drawing.Size(52, 43);
			channel2.Size = size;
			this.CHANNEL.TabIndex = 3;
			this.CHANNEL.TabStop = false;
			this.PRINTER.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control printer = this.PRINTER;
			point = new global::System.Drawing.Point(446, 73);
			printer.Location = point;
			this.PRINTER.Name = "PRINTER";
			global::System.Windows.Forms.Control printer2 = this.PRINTER;
			size = new global::System.Drawing.Size(75, 23);
			printer2.Size = size;
			this.PRINTER.TabIndex = 5;
			this.PRINTER.TabStop = false;
			this.PRINTER.Text = "PRINTER";
			this.PRINTER.UseVisualStyleBackColor = false;
			this.PUNCH.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control punch = this.PUNCH;
			point = new global::System.Drawing.Point(339, 73);
			punch.Location = point;
			this.PUNCH.Name = "PUNCH";
			global::System.Windows.Forms.Control punch2 = this.PUNCH;
			size = new global::System.Drawing.Size(75, 23);
			punch2.Size = size;
			this.PUNCH.TabIndex = 6;
			this.PUNCH.TabStop = false;
			this.PUNCH.Text = "PUNCH";
			this.PUNCH.UseVisualStyleBackColor = false;
			this.KEYBOARD.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control keyboard = this.KEYBOARD;
			point = new global::System.Drawing.Point(238, 73);
			keyboard.Location = point;
			this.KEYBOARD.Name = "KEYBOARD";
			global::System.Windows.Forms.Control keyboard2 = this.KEYBOARD;
			size = new global::System.Drawing.Size(75, 23);
			keyboard2.Size = size;
			this.KEYBOARD.TabIndex = 7;
			this.KEYBOARD.TabStop = false;
			this.KEYBOARD.Text = "KEYBOARD";
			this.KEYBOARD.UseVisualStyleBackColor = false;
			this.READER.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control reader = this.READER;
			point = new global::System.Drawing.Point(132, 73);
			reader.Location = point;
			this.READER.Name = "READER";
			global::System.Windows.Forms.Control reader2 = this.READER;
			size = new global::System.Drawing.Size(75, 23);
			reader2.Size = size;
			this.READER.TabIndex = 8;
			this.READER.TabStop = false;
			this.READER.Text = "READER";
			this.READER.UseVisualStyleBackColor = false;
			this.Label1.AutoSize = true;
			global::System.Windows.Forms.Control label = this.Label1;
			point = new global::System.Drawing.Point(24, 119);
			label.Location = point;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(51, 13);
			label2.Size = size;
			this.Label1.TabIndex = 9;
			this.Label1.Text = "I/O Chan";
			this.Label2.AutoSize = true;
			global::System.Windows.Forms.Control label3 = this.Label2;
			point = new global::System.Drawing.Point(355, 54);
			label3.Location = point;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(125, 13);
			label4.Size = size;
			this.Label2.TabIndex = 10;
			this.Label2.Text = "   COMPUTER OUTPUT";
			this.Label3.AutoSize = true;
			global::System.Windows.Forms.Control label5 = this.Label3;
			point = new global::System.Drawing.Point(366, 20);
			label5.Location = point;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label6 = this.Label3;
			size = new global::System.Drawing.Size(104, 13);
			label6.Size = size;
			this.Label3.TabIndex = 11;
			this.Label3.Text = "COMPUTER INPUT";
			this.Label4.AutoSize = true;
			global::System.Windows.Forms.Control label7 = this.Label4;
			point = new global::System.Drawing.Point(58, 44);
			label7.Location = point;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label8 = this.Label4;
			size = new global::System.Drawing.Size(149, 13);
			label8.Size = size;
			this.Label4.TabIndex = 13;
			this.Label4.Text = "File Name for Punch / Reader";
			this.Timer1.Enabled = true;
			this.CheckBox1.AutoSize = true;
			this.CheckBox1.Checked = true;
			this.CheckBox1.CheckState = global::System.Windows.Forms.CheckState.Checked;
			global::System.Windows.Forms.Control checkBox = this.CheckBox1;
			point = new global::System.Drawing.Point(339, 115);
			checkBox.Location = point;
			this.CheckBox1.Name = "CheckBox1";
			global::System.Windows.Forms.Control checkBox2 = this.CheckBox1;
			size = new global::System.Drawing.Size(74, 17);
			checkBox2.Size = size;
			this.CheckBox1.TabIndex = 14;
			this.CheckBox1.Text = "Ignore CR";
			this.CheckBox1.UseVisualStyleBackColor = true;
			this.CLR_TEXT.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control clr_TEXT = this.CLR_TEXT;
			point = new global::System.Drawing.Point(446, 114);
			clr_TEXT.Location = point;
			this.CLR_TEXT.Name = "CLR_TEXT";
			global::System.Windows.Forms.Control clr_TEXT2 = this.CLR_TEXT;
			size = new global::System.Drawing.Size(75, 23);
			clr_TEXT2.Size = size;
			this.CLR_TEXT.TabIndex = 15;
			this.CLR_TEXT.TabStop = false;
			this.CLR_TEXT.Text = "CLR TEXT";
			this.CLR_TEXT.UseVisualStyleBackColor = false;
			this.CLEAR.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control clear = this.CLEAR;
			point = new global::System.Drawing.Point(132, 114);
			clear.Location = point;
			this.CLEAR.Name = "CLEAR";
			global::System.Windows.Forms.Control clear2 = this.CLEAR;
			size = new global::System.Drawing.Size(75, 23);
			clear2.Size = size;
			this.CLEAR.TabIndex = 16;
			this.CLEAR.TabStop = false;
			this.CLEAR.Text = "MSTR CLR";
			this.CLEAR.UseVisualStyleBackColor = false;
			this.FIL.BackColor = global::System.Drawing.Color.Black;
			this.FIL.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 14.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.FIL.ForeColor = global::System.Drawing.Color.FromArgb(255, 128, 0);
			global::System.Windows.Forms.Control fil = this.FIL;
			point = new global::System.Drawing.Point(27, 8);
			fil.Location = point;
			this.FIL.Name = "FIL";
			global::System.Windows.Forms.Control fil2 = this.FIL;
			size = new global::System.Drawing.Size(216, 29);
			fil2.Size = size;
			this.FIL.TabIndex = 17;
			this.SerialOut.AutoSize = true;
			global::System.Windows.Forms.Control serialOut = this.SerialOut;
			point = new global::System.Drawing.Point(241, 114);
			serialOut.Location = point;
			this.SerialOut.Name = "SerialOut";
			global::System.Windows.Forms.Control serialOut2 = this.SerialOut;
			size = new global::System.Drawing.Size(72, 17);
			serialOut2.Size = size;
			this.SerialOut.TabIndex = 18;
			this.SerialOut.Text = "Serial Out";
			this.SerialOut.UseVisualStyleBackColor = true;
			this.SerialPort1.PortName = "COM3";
			this.File.BackColor = global::System.Drawing.Color.LightGray;
			global::System.Windows.Forms.Control file = this.File;
			point = new global::System.Drawing.Point(264, 14);
			file.Location = point;
			this.File.Name = "File";
			global::System.Windows.Forms.Control file2 = this.File;
			size = new global::System.Drawing.Size(63, 23);
			file2.Size = size;
			this.File.TabIndex = 19;
			this.File.Text = "FILE";
			this.File.UseVisualStyleBackColor = false;
			this.OpenFileDialog1.FileName = "OpenFileDialog1";
			global::System.Drawing.SizeF sizeF = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = sizeF;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.AutoValidate = global::System.Windows.Forms.AutoValidate.Disable;
			size = new global::System.Drawing.Size(533, 691);
			this.ClientSize = size;
			this.Controls.Add(this.File);
			this.Controls.Add(this.SerialOut);
			this.Controls.Add(this.FIL);
			this.Controls.Add(this.CLEAR);
			this.Controls.Add(this.CLR_TEXT);
			this.Controls.Add(this.CheckBox1);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.READER);
			this.Controls.Add(this.KEYBOARD);
			this.Controls.Add(this.PUNCH);
			this.Controls.Add(this.PRINTER);
			this.Controls.Add(this.CHANNEL);
			this.Controls.Add(this.KSR35);
			this.Controls.Add(this.REG_INPUT);
			this.Controls.Add(this.REG_OUTPUT);
			this.ImeMode = global::System.Windows.Forms.ImeMode.On;
			this.Name = "UNIVAC1532";
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "UNIVAC 1532 ";
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x04000092 RID: 146
		private global::System.ComponentModel.IContainer components;
	}
}
