$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore,WindowsBase,PresentationFramework
[xml]$svg=Get-Content epic.svg -Raw
$converter=New-Object Windows.Media.BrushConverter
$sizes=16,20,24,32,40,48,64,96,128,256
$pngs=@()
foreach($size in $sizes){
 $visual=New-Object Windows.Media.DrawingVisual
 $dc=$visual.RenderOpen()
 $scale=$size/1080
 $dc.PushTransform([Windows.Media.ScaleTransform]::new($scale,$scale))
 $dc.DrawRoundedRectangle($converter.ConvertFromString('#3A5BFF'),$null,[Windows.Rect]::new(0,0,1080,1080),226,226)
 $zoom=if($size -le 24){1.49}else{1.36}
 $dc.PushTransform([Windows.Media.ScaleTransform]::new($zoom,$zoom,540,540))
 foreach($path in $svg.svg.path){
 $dc.DrawGeometry($converter.ConvertFromString($path.fill),$null,[Windows.Media.Geometry]::Parse($path.d))
 }
 $dc.Pop();$dc.Pop();$dc.Close()
 $bmp=[Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
 $bmp.Render($visual)
 $enc=[Windows.Media.Imaging.PngBitmapEncoder]::new()
 $enc.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bmp))
 $stream=[IO.MemoryStream]::new();$enc.Save($stream);$pngs+=,($stream.ToArray());$stream.Dispose()
}
$out=[IO.BinaryWriter]::new([IO.File]::Create((Join-Path $PWD 'EpicPlus.ico')))
$out.Write([uint16]0);$out.Write([uint16]1);$out.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
for($i=0;$i -lt $sizes.Count;$i++){
 $w=[byte]($sizes[$i]%256)
 $out.Write($w);$out.Write($w);$out.Write([uint16]0);$out.Write([uint16]1);$out.Write([uint16]32);$out.Write([int]$pngs[$i].Length);$out.Write([int]$offset);$offset+=$pngs[$i].Length
}
foreach($png in $pngs){$out.Write([byte[]]$png)}
$out.Close()
