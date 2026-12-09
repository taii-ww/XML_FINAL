<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:param name="maDeThi" select="''"/>
  <xsl:param name="cauHoiPath" select="'../Data/CauHoi.xml'"/>
  <xsl:param name="monHocPath" select="'../Data/MonHoc.xml'"/>

  <xsl:variable name="cauDoc" select="document($cauHoiPath)"/>
  <xsl:variable name="monDoc" select="document($monHocPath)"/>
  
  <xsl:key name="kCauHoi" match="CauHoi" use="MaCauHoi"/>
  <xsl:key name="kMonHoc" match="MonHoc" use="MaMonHoc"/>

  <xsl:template match="/DanhSachDeThi">
    <html>
      <head>
        <meta charset="utf-8" />
        <title>Đề thi (Bản in)</title>
        <style>
          body { font-family: 'Times New Roman', Times, serif; margin: 0 auto; max-width: 800px; color: #000; line-height: 1.5; }
          .header { text-align: center; margin-bottom: 20px; }
          h1 { font-size: 20px; margin-bottom: 5px; text-transform: uppercase; }
          .info { font-size: 14px; margin-bottom: 15px; font-style: italic; }
          .thongtin { border: 1px dashed #000; padding: 10px; margin-bottom: 20px; font-weight: bold; }
          .cau-hoi { margin-bottom: 15px; page-break-inside: avoid; }
          .dap-an { margin-left: 20px; }
          .vung-tra-loi { border-bottom: 1px dotted #000; height: 30px; margin-left: 20px; }
          @media print {
            body { margin: 0; padding: 0; }
            .page-break { page-break-before: always; }
            /* Đánh số trang tự động (chỉ hoạt động trên một số trình duyệt/plugin in PDF) */
            @page { margin: 2cm; @bottom-right { content: "Trang " counter(page) "/" counter(pages); } }
          }
        </style>
      </head>
      <body>
        <xsl:apply-templates select="DeThi[$maDeThi = '' or MaDeThi = $maDeThi]"/>
      </body>
    </html>
  </xsl:template>

  <xsl:template match="DeThi">
    <xsl:variable name="maMon" select="MaMonHoc"/>
    <xsl:variable name="tenMon">
      <xsl:for-each select="$monDoc">
        <xsl:value-of select="key('kMonHoc', $maMon)/TenMonHoc"/>
      </xsl:for-each>
    </xsl:variable>

    <div class="header">
      <h1><xsl:value-of select="TenDeThi"/></h1>
      <div class="info">
        Môn: <xsl:value-of select="$tenMon"/> | 
        Thời gian: <xsl:value-of select="ThoiGianLamBai"/> phút | 
        Ngày thi: ...........................
      </div>
    </div>

    <div class="thongtin">
      Họ tên thí sinh: ................................................................. 
      SBD: ............................
    </div>

    <xsl:for-each select="CacCauHoi/MaCauHoi">
      <xsl:call-template name="renderCauHoi">
        <xsl:with-param name="ma" select="string(.)"/>
        <xsl:with-param name="stt" select="position()"/>
      </xsl:call-template>
    </xsl:for-each>
  </xsl:template>

  <xsl:template name="renderCauHoi">
    <xsl:param name="ma"/>
    <xsl:param name="stt"/>
    
    <xsl:for-each select="$cauDoc">
      <xsl:variable name="ch" select="key('kCauHoi', $ma)"/>
      
      <div class="cau-hoi">
        <xsl:choose>
          <xsl:when test="not($ch)">
            <p style="color: red;">Câu <xsl:value-of select="$stt"/>: Lỗi - Không tìm thấy mã <xsl:value-of select="$ma"/> trong ngân hàng câu hỏi.</p>
          </xsl:when>
          <xsl:otherwise>
            <p><b>Câu <xsl:value-of select="$stt"/>.</b> <xsl:value-of select="$ch/NoiDung"/></p>
            
            <xsl:choose>
              <!-- Câu tự luận -->
              <xsl:when test="$ch/LoaiCauHoi = 'TuLuan'">
                <!-- 5 dòng kẻ chấm để thí sinh viết bài -->
                <div class="vung-tra-loi"></div>
                <div class="vung-tra-loi"></div>
                <div class="vung-tra-loi"></div>
                <div class="vung-tra-loi"></div>
                <div class="vung-tra-loi"></div>
              </xsl:when>

              <!-- Trắc nghiệm (kể cả dữ liệu cũ chưa có LoaiCauHoi) -->
              <xsl:otherwise>
                  <!-- Chỉ hiện đáp án A, B, C, D không có dấu tích -->
              <div class="dap-an">A. <xsl:value-of select="$ch/DapAnA"/></div>
              <div class="dap-an">B. <xsl:value-of select="$ch/DapAnB"/></div>
              <div class="dap-an">C. <xsl:value-of select="$ch/DapAnC"/></div>
              <div class="dap-an">D. <xsl:value-of select="$ch/DapAnD"/></div>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:otherwise>
        </xsl:choose>
      </div>
    </xsl:for-each>
  </xsl:template>
</xsl:stylesheet>