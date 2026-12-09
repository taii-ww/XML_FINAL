<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output method="html" encoding="utf-8" indent="yes"/>

	<!-- Tham số do C# truyền vào. Nếu không truyền sẽ dùng giá trị mặc định để test -->
	<xsl:param name="maDeThi" select="''"/>
	<!-- Đường dẫn mặc định tính từ vị trí file .xsl (khi test bằng trình duyệt) -->
	<xsl:param name="cauHoiPath" select="'../Data/CauHoi.xml'"/>
	<xsl:param name="monHocPath" select="'../Data/MonHoc.xml'"/>

	<!-- Nạp dữ liệu từ các file XML khác -->
	<xsl:variable name="cauDoc" select="document($cauHoiPath)"/>
	<xsl:variable name="monDoc" select="document($monHocPath)"/>

	<!-- Tạo key để tra cứu nhanh -->
	<xsl:key name="kCauHoi" match="CauHoi" use="MaCauHoi"/>
	<xsl:key name="kMonHoc" match="MonHoc" use="MaMonHoc"/>

	<!-- Template gốc -->
	<xsl:template match="/DanhSachDeThi">
		<html>
			<head>
				<meta charset="utf-8" />
				<title>Đề thi</title>
				<style>
					body {
					font-family: 'Times New Roman', Times, serif;
					margin: 30px auto;
					max-width: 800px;
					color: #333;
					line-height: 1.6;
					}
					h1 {
					text-align: center;
					color: #1f4e79;
					margin-bottom: 5px;
					text-transform: uppercase;
					}
					.info-box {
					text-align: center;
					font-size: 15px;
					color: #444;
					border-bottom: 2px solid #1f4e79;
					padding-bottom: 15px;
					margin-bottom: 25px;
					}
					.info-box span { margin: 0 10px; font-weight: bold; }
					.cau-hoi {
					margin-bottom: 25px;
					page-break-inside: avoid;
					}
					.cau-hoi p { margin: 5px 0; }
					.dap-an {
					margin-left: 25px;
					margin-bottom: 5px;
					}
					.dap-an-dung {
					color: #0a7a2f;
					font-weight: bold;
					}
					.goi-y {
					color: blue;
					}
					.loi {
					color: #b00020;
					font-style: italic;
					}
				</style>
			</head>
			<body>
				<!-- Lọc đề thi theo mã (nếu có truyền vào), nếu không thì render tất cả -->
				<xsl:apply-templates select="DeThi[$maDeThi = '' or MaDeThi = $maDeThi]"/>
			</body>
		</html>
	</xsl:template>

	<!-- Template render 1 đề thi -->
	<xsl:template match="DeThi">
		<xsl:variable name="maMon" select="MaMonHoc"/>

		<!-- Lấy tên môn học bằng key từ file MonHoc.xml -->
		<xsl:variable name="tenMon">
			<xsl:for-each select="$monDoc">
				<xsl:value-of select="key('kMonHoc', $maMon)/TenMonHoc"/>
			</xsl:for-each>
		</xsl:variable>

		<!-- Header -->
		<h1>
			<xsl:value-of select="TenDeThi"/>
		</h1>
		<div class="info-box">
			Môn: <span>
				<xsl:value-of select="$tenMon"/>
			</span> |
			Thời gian: <span>
				<xsl:value-of select="ThoiGianLamBai"/> phút
			</span> |
			Số câu: <span>
				<xsl:value-of select="count(CacCauHoi/MaCauHoi)"/>
			</span> <br/>
			Người tạo: <span>
				<xsl:value-of select="NguoiTao"/>
			</span> |
			Ngày tạo: <span>
				<xsl:value-of select="NgayTao"/>
			</span>
		</div>

		<!-- Duyệt danh sách câu hỏi theo thứ tự (vị trí chính là ThuTu) -->
		<xsl:for-each select="CacCauHoi/MaCauHoi">
			<xsl:call-template name="renderCauHoi">
				<xsl:with-param name="ma" select="string(.)"/>
				<xsl:with-param name="stt" select="position()"/>
			</xsl:call-template>
		</xsl:for-each>
	</xsl:template>

	<!-- Template render 1 câu hỏi -->
	<xsl:template name="renderCauHoi">
		<xsl:param name="ma"/>
		<xsl:param name="stt"/>

		<!-- Đổi context sang file CauHoi.xml để dùng key -->
		<xsl:for-each select="$cauDoc">
			<xsl:variable name="ch" select="key('kCauHoi', $ma)"/>

			<div class="cau-hoi">
				<xsl:choose>
					<!-- Nếu không tìm thấy câu hỏi trong CauHoi.xml -->
					<xsl:when test="not($ch)">
						<p class="loi">
							Câu <xsl:value-of select="$stt"/>: Lỗi - Không tìm thấy mã <xsl:value-of select="$ma"/> trong ngân hàng câu hỏi.
						</p>
					</xsl:when>

					<!-- Nếu tìm thấy -->
					<xsl:otherwise>
						<p>
							<b>
								Câu <xsl:value-of select="$stt"/>.
							</b>
							<xsl:value-of select="$ch/NoiDung"/>
						</p>

						<xsl:choose>
							<!-- Câu tự luận -->
							<xsl:when test="$ch/LoaiCauHoi = 'TuLuan'">
								<xsl:if test="normalize-space($ch/DapAnDung) != ''">
									<div class="dap-an goi-y">
										Đáp án gợi ý: <xsl:value-of select="$ch/DapAnDung"/>
									</div>
								</xsl:if>
							</xsl:when>

							<!-- Trắc nghiệm (kể cả dữ liệu cũ chưa có LoaiCauHoi) -->
							<xsl:otherwise>
									<!-- Render 4 đáp án -->
							<xsl:call-template name="renderDapAn">
								<xsl:with-param name="chu" select="'A'"/>
								<xsl:with-param name="text" select="string($ch/DapAnA)"/>
								<xsl:with-param name="dapAnDung" select="string($ch/DapAnDung)"/>
							</xsl:call-template>
							<xsl:call-template name="renderDapAn">
								<xsl:with-param name="chu" select="'B'"/>
								<xsl:with-param name="text" select="string($ch/DapAnB)"/>
								<xsl:with-param name="dapAnDung" select="string($ch/DapAnDung)"/>
							</xsl:call-template>
							<xsl:call-template name="renderDapAn">
								<xsl:with-param name="chu" select="'C'"/>
								<xsl:with-param name="text" select="string($ch/DapAnC)"/>
								<xsl:with-param name="dapAnDung" select="string($ch/DapAnDung)"/>
							</xsl:call-template>
							<xsl:call-template name="renderDapAn">
								<xsl:with-param name="chu" select="'D'"/>
								<xsl:with-param name="text" select="string($ch/DapAnD)"/>
								<xsl:with-param name="dapAnDung" select="string($ch/DapAnDung)"/>
							</xsl:call-template>
							</xsl:otherwise>
						</xsl:choose>
					</xsl:otherwise>
				</xsl:choose>
			</div>
		</xsl:for-each>
	</xsl:template>

	<!-- Template render từng đáp án -->
	<xsl:template name="renderDapAn">
		<xsl:param name="chu"/>
		<xsl:param name="text"/>
		<xsl:param name="dapAnDung"/>

		<div class="dap-an">
			<xsl:if test="$chu = $dapAnDung">
				<xsl:attribute name="class">dap-an dap-an-dung</xsl:attribute>
			</xsl:if>
			<xsl:value-of select="$chu"/>. <xsl:value-of select="$text"/>
			<xsl:if test="$chu = $dapAnDung"> ✔</xsl:if>
		</div>
	</xsl:template>

</xsl:stylesheet>